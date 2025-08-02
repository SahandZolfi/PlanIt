using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using PlanIt.Application.DTOs;
using PlanIt.Application.Exceptions;
using PlanIt.Application.IRepositories;
using PlanIt.Application.Models;
using PlanIt.Application.Security;
using PlanIt.Common.Enums;
using PlanIt.Domain.Entities.UserEntities;
using PlanIt.Persistence.Services;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace PlanIt.Server.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class UserController(IGenericRepository<AccountActivity> _accountActivityRepository, IGenericRepository<UserTempCode> _userTempCodeRepository, IUserRepository _userRepository, IAuthManager _authManager, IMapper _mapper) : ControllerBase
    {
        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers([FromQuery] QueryParameters queryParameters)
        {
            var result = await _userRepository.GetListAsync<UserDTO>(queryParameters);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("GetUser")]
        public async Task<IActionResult> GetUser([BindRequired] string id)
        {
            var result = await _userRepository.GetAsync<UserDTO>(id);
            return Ok(result);
        }

        [HttpPost("RegisterUser")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserDTO registerUserDTO)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            registerUserDTO.EmailAddress = registerUserDTO.EmailAddress.ToLower();
            registerUserDTO.Username = registerUserDTO.Username.ToLower();
            var registerTuple = await _authManager.RegisterAsync(registerUserDTO);
            //check if there is any errors or our returning user is null
            if (registerTuple.Item1.Any() || registerTuple.Item2 == null)
            {
                return BadRequest(registerTuple.Item1);
            }
            Random generator = new Random();
            string code = generator.Next(0, 1000000).ToString("D6");
            UserTempCode userTempCode = new()
            {
                Id = Guid.NewGuid().ToString(),
                CreationDateTime = DateTime.Now,
                ExpireDateTime = DateTime.Now.AddMinutes(10),
                UserId = registerTuple.Item2.Id,
                CodeHash = code.ToBase64Encoded()
            };
            await _userTempCodeRepository.AddAsync(userTempCode);
            string mailBody = $"<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">\r\n    <tr>\r\n      <td align=\"center\" style=\"padding: 20px;\">\r\n        <h1 style=\"color: #333;\">Verify Your Email Address</h1>\r\n        <p style=\"font-size: 16px; color: #666;\">\r\n          Thank you for signing up! Please use the following activation code to verify your email address:\r\n        </p>\r\n        <p style=\"font-size: 24px; font-weight: bold; color: #007bff;\">\r\n          {code}\r\n        </p>\r\n      </td>\r\n    </tr>\r\n  </table>";
            await EmailService.SendEmailAsync(to: registerUserDTO.EmailAddress, subject: "PlanIt Account Activation", body: mailBody, isBodyHTML: true);
            return Ok($"Registeration was completed.The Activation Code was sent to {registerTuple.Item2.EmailAddress}");
        }

        [HttpPost("ActivateEmail")]
        public async Task<IActionResult> ActivateEmail([BindRequired] string activationCode, [BindRequired][DataType(DataType.EmailAddress)] string emailAddress)
        {
            emailAddress = emailAddress.ToLower();
            var user = await _userRepository.GetAsync<User>(expression: x => x.EmailAddress == emailAddress && x.IsEmailVerified == false);
            if (user == null)
                return BadRequest("No valid user found for this action");
            var tempCode = await _userTempCodeRepository.GetAsync<UserTempCodeEmailActivationResponseDTO>(x => x.TempCodeType == TempCodeType.EmailActivation && x.CodeHash == activationCode.ToBase64Encoded() && x.UserId == user.Id);
            if (tempCode == null)
                return BadRequest("Invalid Code!");
            if (tempCode.ExpireDateTime.IsExpired())
                return BadRequest("Expired Code!");
            user.IsEmailVerified = true;
            await _userRepository.UpdateAsync(user);
            await _accountActivityRepository.AddAsync(new()
            {
                Id = Guid.NewGuid().ToString(),
                AccountActivityType = Common.Enums.AccountActivityType.EmailActivation,
                Description = $"User with email ({user.EmailAddress}) was activated.",
                CreationDateTime = DateTime.Now,
                UserId = user.Id,
            });
            await _userTempCodeRepository.DeleteAsync(tempCode.Id);
            return Ok("Your account was activated successfully");
        }

        [HttpPost("SendEmailActivationCode")]
        public async Task<IActionResult> SendEmailActivationCode([BindRequired][DataType(DataType.EmailAddress)] string emailAddress)
        {
            emailAddress = emailAddress.ToLower();
            var user = await _userRepository.GetAsync<User>(x => x.EmailAddress == emailAddress && x.IsEmailVerified == false);
            if (user == null)
                return BadRequest("No Valid User found for this action");
            var userPastTempCodes = await _userTempCodeRepository.GetListAsync(x => x.UserId == user.Id && x.TempCodeType == TempCodeType.EmailActivation);
            await _userTempCodeRepository.DeleteRangeAsync(userPastTempCodes);
            Random generator = new Random();
            string code = generator.Next(0, 1000000).ToString("D6");
            UserTempCode userTempCode = new()
            {
                Id = Guid.NewGuid().ToString(),
                CreationDateTime = DateTime.Now,
                ExpireDateTime = DateTime.Now.AddMinutes(10),
                UserId = user.Id,
                CodeHash = code.ToBase64Encoded()
            };
            await _userTempCodeRepository.AddAsync(userTempCode);
            string mailBody = $"<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">\r\n    <tr>\r\n      <td align=\"center\" style=\"padding: 20px;\">\r\n        <h1 style=\"color: #333;\">Verify Your Email Address</h1>\r\n        <p style=\"font-size: 16px; color: #666;\">\r\n          Thank you for signing up! Please use the following activation code to verify your email address:\r\n        </p>\r\n        <p style=\"font-size: 24px; font-weight: bold; color: #007bff;\">\r\n          {code}\r\n        </p>\r\n      </td>\r\n    </tr>\r\n  </table>";
            await EmailService.SendEmailAsync(to: user.EmailAddress, subject: "PlanIt Account Activation", body: mailBody, isBodyHTML: true);
            return Ok($"The Activation Code was sent to {user.EmailAddress}");
        }

        [HttpPost("LoginUser")]
        public async Task<IActionResult> LoginUser([FromBody] LoginUserDTO loginUserDTO)
        {
            LoginResponseModel result = await _authManager.LoginAsync(loginUserDTO);
            if (!result.IsValidLogin)
                return BadRequest(result.ErrorMessage);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("GetUserForEdit")]
        public async Task<IActionResult> GetUserForEdit()
        {
            var userId = User.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Name).Value;
            var result = await _userRepository.GetAsync<UserForEditingDTO>(expression: x => x.Id == userId);
            return Ok(result);
        }

        [Authorize]
        [HttpPut("EditUser")]
        public async Task<IActionResult> EditUser([FromBody] UserForEditingDTO userForEditingDTO)
        {
            string userId = User.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Name).Value;
            var user = await _userRepository.GetAsync<User>(expression: x => x.Id == userId);
            string currentUsername = user.Username;
            string currentFullName = user.FullName;
            bool isUsernameEdited = userForEditingDTO.Username.ToLower() != currentUsername;
            bool isFullNameEdited = userForEditingDTO.FullName != currentFullName;
            if (isUsernameEdited || isFullNameEdited)
            {
                if (await _userRepository.GetAsync<User>(x => x.Username == userForEditingDTO.Username) != null && isUsernameEdited)
                    return BadRequest("Username already exists");
                if (isUsernameEdited) user.Username = userForEditingDTO.Username.ToLower();
                if (isFullNameEdited) user.FullName = userForEditingDTO.FullName;
                await _userRepository.UpdateAsync(user);
                var accountActivity = new AccountActivity()
                {
                    Id = Guid.NewGuid().ToString(),
                    AccountActivityType = AccountActivityType.UserUpdate,
                    CreationDateTime = DateTime.Now,
                    Description = (isUsernameEdited && isFullNameEdited) ? $"Username updated from ({currentUsername}) to ({user.Username}), and Full Name updated from ({currentFullName}) to ({user.FullName})" : isFullNameEdited ? $"Full Name updated from ({currentFullName}) to ({user.FullName})" : isUsernameEdited ? $"Username updated from ({currentUsername}) to ({user.Username})" : "User Updated",
                    UserId = userId
                };
                await _accountActivityRepository.AddAsync(accountActivity);
                return Ok($"User was updated.");
            }
            return Ok("No thing was updated");
        }

        //[HttpGet("CheckPass")]
        //public async Task<IActionResult> CheckPass(string password)
        //{
        //    string hashedPassword = "Rte1+jCXAqbjH06vrL1d5rhnMMemK+2ixUlpDqWioD4QT3aGvoHLhSeV6m0QpzBw";
        //    bool isOk = HashHelper.VerifyPassword(password, hashedPassword);
        //    return Ok(isOk);
        //}

    }
}
