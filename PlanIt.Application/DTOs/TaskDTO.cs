using PlanIt.Domain.Entities.TaskEntites;
using System.ComponentModel.DataAnnotations;

namespace PlanIt.Application.DTOs;

public class CreateTaskGroupDTO
{
    [Display(Name = "Title")]
    [Required(ErrorMessage = "Enter the {0}")]
    [MaxLength(40,ErrorMessage = "{0} can not be more than {1} characters")]
    public string Title { get; set; }
}

public class TaskGroupDTO
{
    public string Id { get; set; }

    public string Title { get; set; }

    public List<TaskItemDTO> TaskItems { get; set; }
}

public class CreateTaskItemDTO
{
    [Display(Name = "Title")]
    [Required(ErrorMessage = "Enter the {0}")]
    [MaxLength(50, ErrorMessage = "{0} can not be more than {1} characters")]
    public string Title { get; set; }

    [Display(Name = "Title")]
    [MaxLength(250, ErrorMessage = "{0} can not be more than {1} characters")]
    public string? Note { get; set; }

    [Required]
    public string TaskGroupId { get; set; }
}

public class TaskItemDTO
{
    public string Id { get; set; }

    public string Title { get; set; }

    public string Note { get; set; }

    public bool isDone { get; set; }

    public DateTime CreationDateTime { get; set; }
}

public class TaskForEditDTO
{
    [Display(Name = "Title")]
    [Required(ErrorMessage = "Enter the {0}")]
    [MaxLength(50, ErrorMessage = "{0} can not be more than {1} characters")]
    public string Title { get; set; }

    [Display(Name = "Title")]
    [MaxLength(250, ErrorMessage = "{0} can not be more than {1} characters")]
    public string? Note { get; set; }

    [Required]
    public string TaskGroupId { get; set; }
}
