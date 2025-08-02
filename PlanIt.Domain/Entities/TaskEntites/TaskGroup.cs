using PlanIt.Domain.Entities.UserEntities;

namespace PlanIt.Domain.Entities.TaskEntites;

public class TaskGroup
{
    public string Id { get; set; }

    public string Title { get; set; }

    public virtual List<TaskItem> TaskItems { get; set; }

    public string UserId { get; set; }
    public User User { get; set; }
}
