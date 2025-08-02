using AutoMapper;
using PlanIt.Application.DTOs;
using PlanIt.Domain.Entities.TaskEntites;
using PlanIt.Domain.Entities.UserEntities;

namespace PlanIt.Application.MapperProfiles
{
    public class MapperInitializer : Profile
    {
        public MapperInitializer()
        {
            #region User & Role mappings
            CreateMap<User, UserDTO>().ReverseMap();
            CreateMap<User, RegisterUserDTO>().ReverseMap();
            CreateMap<User, UserRegisterResponseDTO>().ReverseMap();
            CreateMap<UserTempCode, UserTempCodeEmailActivationResponseDTO>().ReverseMap();
            CreateMap<User, UserForEditingDTO>().ReverseMap();
            CreateMap<Role, RoleDTO>().ReverseMap();
            #endregion

            #region Task mappings
            CreateMap<TaskGroup,CreateTaskGroupDTO>().ReverseMap();
            CreateMap<TaskGroup,TaskGroupDTO>().ReverseMap();
            CreateMap<TaskItem,CreateTaskItemDTO>().ReverseMap();
            CreateMap<TaskItem, TaskItemDTO>().ReverseMap();
            CreateMap<TaskItem,TaskForEditDTO>().ReverseMap();
            #endregion
        }
    }
}
