using PlanIt.Application.DTOs;
using PlanIt.Domain.Entities.UserEntities;
using System.Linq.Expressions;

namespace PlanIt.Application.IRepositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<UserDTO> DoesUserExist(Expression<Func<User, bool>> expression);
    }
}
