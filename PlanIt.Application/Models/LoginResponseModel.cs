namespace PlanIt.Application.Models;

public class LoginResponseModel
{
    public bool IsValidLogin { get; set; }

    public string ErrorMessage { get; set; }

    public string Token { get; set; }
}
