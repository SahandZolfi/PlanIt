namespace PlanIt.Domain.Entities.TaskEntites;

public class TaskItem
{
    public string Id { get; set; }

    public string Title { get; set; }

    public string Note { get; set; }

    public bool isDone { get; set; }

    public DateTime CreationDateTime { get; set; }


    public string TaskGroupId { get; set; }
    public TaskGroup TaskGroup { get; set; }
}
