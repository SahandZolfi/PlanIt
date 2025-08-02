using PlanIt.Common.Enums;
using PlanIt.Domain.Entities.UserEntities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanIt.Application.DTOs
{
    public class UserDTO
    {
        public string Username { get; set; }

        public string EmailAddress { get; set; }

        public string FullName { get; set; }

        public RoleDTO Role { get; set; }
    }

    public class UserForEditingDTO
    {
        [Display(Name = "Username")]
        [Required(ErrorMessage = "{0} is required")]
        [MaxLength(15, ErrorMessage = "{0} can not be more than {1} characters")]
        [MinLength(5, ErrorMessage = "{0} must contain {2} or more characters")]
        public string Username { get; set; }

        [Display(Name = "Full Name")]
        [Required(ErrorMessage = "{0} is required")]
        [MaxLength(40, ErrorMessage = "{0} can not be more than {1} characters")]
        [MinLength(5, ErrorMessage = "{0} must contain {2} or more characters")]
        public string FullName { get; set; }
    }

    public class UserRegisterResponseDTO
    {
        public string Id { get; set; }

        public string Username { get; set; }

        public string EmailAddress { get; set; }

        public string FullName { get; set; }

        public RoleDTO Role { get; set; }
    }

    public class RegisterUserDTO
    {
        [Display(Name = "Username")]
        [Required(ErrorMessage = "{0} is required")]
        [Length(minimumLength: 5, 15, ErrorMessage = "{0} must contain at least {1} characters and maximum of {2} characters")]
        public string Username { get; set; }

        [Display(Name = "Email Address")]
        [Required(ErrorMessage = "{0} is required")]
        [MaxLength(320, ErrorMessage = "{0} can not be more than {1} characters")]
        [DataType(DataType.EmailAddress,ErrorMessage = "{0} IS invalid")]
        public string EmailAddress { get; set; }

        [Display(Name = "Full Name")]
        [Required(ErrorMessage = "{0} is required")]
        [MaxLength(40, ErrorMessage = "{0} can not be more than {1} characters")]
        [MinLength(5, ErrorMessage = "{0} must contain {2} or more characters")]
        public string FullName { get; set; }

        [Display(Name = "Password")]
        [Required(ErrorMessage = "{0} is required")]
        [MaxLength(25, ErrorMessage = "{0} can not be more than {1} characters")]
        [DataType(DataType.Password,ErrorMessage = "Invalid Password")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{8,25}$",ErrorMessage = "{0} must be Minimum eight characters, conatin at least one letter and one number, and no signs")]
        public string Password { get; set; }
    }

    public class UserTempCodeEmailActivationResponseDTO
    {
        public string Id { get; set; }

        public DateTime CreationDateTime { get; set; }

        public DateTime ExpireDateTime { get; set; }

        public string UserId { get; set; }
    }

    public class LoginUserDTO()
    {
        [Display(Name = "Username Or Email")]
        [Required(ErrorMessage = "Enter your {0}")]
        public string UsernameOrEmail { get; set; }

        [Display(Name = "Password")]
        [Required(ErrorMessage = "Enter your {0}")]
        public string Password { get; set; }

        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }
    }
}
