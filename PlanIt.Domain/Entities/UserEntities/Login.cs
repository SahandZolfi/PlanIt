namespace PlanIt.Domain.Entities.UserEntities;

public class Login
{
    public string Id { get; set; }

    public DateTime LoginDateTime { get; set; }

    public string IPAddress { get; set; }

    public string DeviceName { get; set; }

    public string ClientName { get; set; }


    public string UserId { get; set; }
    public User User { get; set; }
}
