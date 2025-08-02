using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanIt.Application.Models
{
    public enum IdentityErrorType
    {
        UsernameExistingError,
        EmailExistingError
    }

    public class IdentityError
    {
        public IdentityErrorType IdentityErrorType { get; set; }

        public string ErrorMessage { get; set; }
    }
}
