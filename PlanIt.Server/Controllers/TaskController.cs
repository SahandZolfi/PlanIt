using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlanIt.Application.DTOs;
using PlanIt.Application.IRepositories;
using PlanIt.Domain.Entities.TaskEntites;
using System.IdentityModel.Tokens.Jwt;

namespace PlanIt.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskGroupRepository _taskGroupRepository;
        private readonly ITaskItemRepository _taskItemRepository;
        private readonly IMapper _mapper;

        public TaskController(ITaskGroupRepository taskGroupRepository, ITaskItemRepository taskItemRepository, IMapper mapper)
        {
            _taskGroupRepository = taskGroupRepository;
            _taskItemRepository = taskItemRepository;
            _mapper = mapper;
        }

        [HttpGet("GetMyTaskGroups")]
        public async Task<IActionResult> GetMyTaskGroups()
        {
            string userId = User.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Name).Value;
            var result = await _taskGroupRepository.GetListAsync<TaskGroupDTO>(x => x.UserId == userId);
            return Ok(result);
        }

        [HttpGet("GetTaskGroup/{id}")]
        public async Task<IActionResult> GetTaskGroup(string id)
        {
            string userId = User.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Name).Value;
            var result = await _taskGroupRepository.GetAsync<TaskGroupDTO>(x => x.UserId == userId && x.Id == id);
            return Ok(result);
        }

        [HttpGet("GetTaskItem/{id}")]
        public async Task<IActionResult> GetTaskItem(string id)
        {
            string userId = User.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Name).Value;
            var result = await _taskItemRepository.GetAsync<TaskItemDTO>(x => x.Id == id && x.TaskGroup.UserId == userId);
            return Ok(result);
        }


        [HttpPost("CreateTaskGroup")]
        public async Task<IActionResult> CreateTaskGroup([FromBody] CreateTaskGroupDTO createTaskGroupDTO)
        {
            var taskGroup = await _taskGroupRepository.AddAsync(new()
            {
                Id = Guid.NewGuid().ToString(),
                Title = createTaskGroupDTO.Title,
                UserId = User.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Name).Value,
            });
            return CreatedAtAction(nameof(GetTaskGroup), new { id = taskGroup.Id }, null);
        }

        [HttpPost("CreateTaskItem")]
        public async Task<IActionResult> CreateTaskItem([FromBody] CreateTaskItemDTO createTaskItemDTO)
        {
            var taskItem = _mapper.Map<TaskItem>(createTaskItemDTO);
            taskItem.Id = Guid.NewGuid().ToString();
            taskItem.CreationDateTime = DateTime.Now;
            var result = await _taskItemRepository.AddAsync(taskItem);
            return CreatedAtAction(nameof(GetTaskItem), new { id = result.Id }, null);
        }

        [HttpPost("TaskDone/{id}")]
        public async Task<IActionResult> TaskDone(string id)
        {
            var userId = User.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Name).Value;
            var task = await _taskItemRepository.GetAsync<TaskItem>(x => x.Id == id && x.TaskGroup.UserId == userId);
            task.isDone = !task.isDone ? true : false;
            await _taskItemRepository.UpdateAsync(task);
            return Ok("Task is Done");
        }

        [HttpGet("GetTaskForEdit/{id}")]
        public async Task<IActionResult> GetTaskForEdit(string id)
        {
            var userId = User.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Name).Value;
            var result = await _taskItemRepository.GetAsync<TaskForEditDTO>(x => x.Id == id && x.TaskGroup.UserId == userId);
            return Ok(result);
        }

        [HttpPut("EditTask/{id}")]
        public async Task<IActionResult> EditTask(string id, TaskForEditDTO taskForEditDTO)
        {
            var userId = User.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Name).Value;
            var task = await _taskItemRepository.GetAsync<TaskItem>(x => x.Id == id && x.TaskGroup.UserId == userId);
            bool isEdited = task.Title != taskForEditDTO.Title || task.Note != taskForEditDTO.Note || task.TaskGroupId != taskForEditDTO.TaskGroupId;
            if (!isEdited)
            {

            }
            else
            {
                _mapper.Map(taskForEditDTO, task);
                await _taskItemRepository.UpdateAsync(task);
            }
            return Ok("Task Updated successfully!");
        }

        [HttpDelete("DeleteTask/{id}")]
        public async Task<IActionResult> DeleteTask(string id)
        {
            var userId = User.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Name).Value;
            var task = await _taskItemRepository.GetAsync<TaskItem>(x => x.Id == id && x.TaskGroup.UserId == userId);
            await _taskItemRepository.DeleteAsync(task);
            return Ok("Task was Deleted Successfully!");
        }
    }
}
