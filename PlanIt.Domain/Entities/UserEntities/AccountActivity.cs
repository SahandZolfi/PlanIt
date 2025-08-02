using PlanIt.Common.Enums;

namespace PlanIt.Domain.Entities.UserEntities;

public class AccountActivity
{
    public string Id { get; set; }

    public AccountActivityType AccountActivityType { get; set; }

    public string Description { get; set; }

    public DateTime CreationDateTime { get; set; }


    public string UserId { get; set; }
    public User User { get; set; }
}
