using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PlanIt.Application.DTOs;
using PlanIt.Application.Exceptions;
using PlanIt.Application.IRepositories;
using PlanIt.Domain.Entities.UserEntities;
using PlanIt.Persistence.DataBaseContext;
using System.Linq.Expressions;

namespace PlanIt.Persistence.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        private readonly IMapper _mapper;
        private readonly PlanItDBContext _context;
        private readonly DbSet<User> _table;
        public UserRepository(PlanItDBContext context, IMapper mapper) : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
            _table = _context.Set<User>();
        }

        public async Task<UserDTO> DoesUserExist(Expression<Func<User, bool>> expression)
        {
            IQueryable<User> query = _table;
            var entity = await query.AsNoTracking().SingleOrDefaultAsync(expression);
            return _mapper.Map<UserDTO>(entity);
        }

        public override async Task<UserDTO> GetAsync<UserDTO>(string id)
        {
            var result = await _table.Include(x => x.Role).SingleOrDefaultAsync(x => x.Id == id);
            if (result == null)
                throw new NotFoundException(typeof(User).Name, !id.IsNullOrEmpty() ? id : "No KEY provided");
            return _mapper.Map<UserDTO>(result);
        }
    }
}
