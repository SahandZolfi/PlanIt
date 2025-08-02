using PlanIt.Application.DTOs;
using PlanIt.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanIt.Application.IRepositories
{
    public interface IAuthManager
    {
        Task<Tuple<List<IdentityError>, UserRegisterResponseDTO>> RegisterAsync(RegisterUserDTO registerUserDTO);
        Task<LoginResponseModel> LoginAsync(LoginUserDTO loginUserDTO);
    }
}
