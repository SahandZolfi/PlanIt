using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using PlanIt.Application.DTOs;
using PlanIt.Application.IRepositories;
using PlanIt.Application.Models;
using PlanIt.Application.Security;
using PlanIt.Domain.Entities.UserEntities;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PlanIt.Persistence.Repositories
{
    public class AuthManager(IMapper _mapper, ILogger<AuthManager> _logger, IUserRepository _userRepository, IGenericRepository<AccountActivity> _accountActivityRepository, IConfiguration _configuration) : IAuthManager
    {
        private User _user;

        public async Task<LoginResponseModel> LoginAsync(LoginUserDTO loginUserDTO)
        {
            loginUserDTO.UsernameOrEmail = loginUserDTO.UsernameOrEmail;
            _logger.LogInformation($"Login Attempt for user ({loginUserDTO.UsernameOrEmail})");
            _user = await _userRepository.GetAsync<User>(x => x.Username == loginUserDTO.UsernameOrEmail || x.EmailAddress == loginUserDTO.UsernameOrEmail && x.IsEmailVerified == true);
            if (_user != null)
                if (HashHelper.VerifyPassword(loginUserDTO.Password, _user.PasswordHash))
                {
                    return new LoginResponseModel() { IsValidLogin = true, Token = await GenerateToken(), ErrorMessage = "" };
                }
                else
                    return new LoginResponseModel() { Token = "", IsValidLogin = false, ErrorMessage = "Invalid Information to login" };
            else
                return new LoginResponseModel() { Token = "", IsValidLogin = false, ErrorMessage = "Invalid Information to login" };
        }

        public async Task<Tuple<List<IdentityError>, UserRegisterResponseDTO>> RegisterAsync(RegisterUserDTO registerUserDTO)
        {
            List<IdentityError> identityErrors = new();
            _user = _mapper.Map<User>(registerUserDTO);
            var existingUser = await _userRepository.DoesUserExist(expression: x => x.Username == registerUserDTO.Username || x.EmailAddress == registerUserDTO.EmailAddress);
            if (existingUser != null)
            {
                if (existingUser.Username == registerUserDTO.Username) identityErrors.Add(new() { IdentityErrorType = IdentityErrorType.UsernameExistingError, ErrorMessage = "Another user exists with this username" });
                if (existingUser.EmailAddress == registerUserDTO.EmailAddress) identityErrors.Add(new() { IdentityErrorType = IdentityErrorType.EmailExistingError, ErrorMessage = "Another user exists with this email address" });
            }
            else
            {
                _user.Id = Guid.NewGuid().ToString();
                //Argon2 Hashing
                _user.PasswordHash = HashHelper.HashPassword(registerUserDTO.Password);
                _user.RegisterDateTime = DateTime.Now;
                await _userRepository.AddAsync(_user);
                await _accountActivityRepository.AddAsync(new()
                {
                    Id = Guid.NewGuid().ToString(),
                    AccountActivityType = Common.Enums.AccountActivityType.UserRegisteration,
                    Description = $"User Registered with email : ({_user.EmailAddress}).",
                    CreationDateTime = DateTime.Now,
                    UserId = _user.Id,
                });
            }

            return Tuple.Create(identityErrors, _mapper.Map<UserRegisterResponseDTO>(_user));
        }

        private async Task<string> GenerateToken(bool rememberMe = false)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:Key"]));

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Name, _user.Id),
                new Claim(JwtRegisteredClaimNames.Email,_user.EmailAddress),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                expires: rememberMe ? DateTime.Now.AddDays(Convert.ToInt32(_configuration["JwtSettings:ExpiresWhileRememberCheckedInDay"])) : DateTime.Now.AddDays(Convert.ToInt32(_configuration["JwtSettings:ExpiresDefault"])),
                claims: claims,
                signingCredentials: credentials
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
