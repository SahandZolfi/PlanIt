using PlanIt.Domain.Entities.TaskEntites;

namespace PlanIt.Domain.Entities.UserEntities;

public class User
{
    public string Id { get; set; }

    public string Username { get; set; }

    public string EmailAddress { get; set; }

    public string PasswordHash { get; set; }

    public string FullName { get; set; }

    public bool IsEmailVerified { get; set; }

    public DateTime RegisterDateTime { get; set; }


    public int RoleId { get; set; }
    public Role Role { get; set; }

    public virtual List<AccountActivity> AccountActivities { get; set; }

    public virtual List<TaskGroup> TaskGroups { get; set; }
}
