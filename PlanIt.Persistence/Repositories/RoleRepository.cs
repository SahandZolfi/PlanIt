using AutoMapper;
using PlanIt.Application.IRepositories;
using PlanIt.Domain.Entities.UserEntities;
using PlanIt.Persistence.DataBaseContext;

namespace PlanIt.Persistence.Repositories
{
    public class RoleRepository : GenericRepository<Role>, IRoleRepository
    {
        private readonly IMapper _mapper;
        private readonly PlanItDBContext _context;
        public RoleRepository(PlanItDBContext context, IMapper mapper) : base(context, mapper)
        {
            _mapper = mapper;
            _context = context;
        }
    }
}
