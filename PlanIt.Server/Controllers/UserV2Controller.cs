using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PlanIt.Server.Controllers
{
    [ApiVersion("2.0")]
    [Route("api/[controller]")]
    [Route("api/v{version:apiVersion}/User")]
    [ApiController]
    public class UserV2Controller : ControllerBase
    {
        [HttpGet("GetTest")]
        public IActionResult GetTest() 
        {
            return Ok("Okkkk");
        }
    }
}
