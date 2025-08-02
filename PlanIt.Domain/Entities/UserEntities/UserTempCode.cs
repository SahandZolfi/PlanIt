using PlanIt.Common.Enums;

namespace PlanIt.Domain.Entities.UserEntities;

public class UserTempCode
{
    public string Id { get; set; }

    public string CodeHash { get; set; }

    public TempCodeType TempCodeType { get; set; }

    public DateTime CreationDateTime { get; set; }

    public DateTime ExpireDateTime { get; set; }

    public string UserId { get; set; }
    public User User { get; set; }
}
