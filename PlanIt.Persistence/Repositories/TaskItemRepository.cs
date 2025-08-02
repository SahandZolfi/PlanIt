using AutoMapper;
using PlanIt.Application.IRepositories;
using PlanIt.Domain.Entities.TaskEntites;
using PlanIt.Persistence.DataBaseContext;

namespace PlanIt.Persistence.Repositories
{
    public class TaskItemRepository : GenericRepository<TaskItem>, ITaskItemRepository
    {
        public TaskItemRepository(PlanItDBContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
