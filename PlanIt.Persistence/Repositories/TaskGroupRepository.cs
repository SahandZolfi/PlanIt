using AutoMapper;
using PlanIt.Application.IRepositories;
using PlanIt.Domain.Entities.TaskEntites;
using PlanIt.Persistence.DataBaseContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanIt.Persistence.Repositories
{
    public class TaskGroupRepository : GenericRepository<TaskGroup>, ITaskGroupRepository
    {
        public TaskGroupRepository(PlanItDBContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
