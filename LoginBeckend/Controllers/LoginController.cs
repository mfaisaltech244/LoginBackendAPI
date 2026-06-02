using Microsoft.AspNetCore.Mvc;
using LoginBeckend.DTOs;
namespace LoginBeckend.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LoginController : ControllerBase
    {
        [HttpPost]
        public IActionResult Login([FromBody] LoginRequest model)
        {
          
            if (model.Username == "admin" && model.Password == "password")
            {
                return Ok(new { Message = "Login successful!" });
            }
            else
            {
                return Unauthorized(new { Message = "Invalid username or password." });
            }
        }
    }
}
