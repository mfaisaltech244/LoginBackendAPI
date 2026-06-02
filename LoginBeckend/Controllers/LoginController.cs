using Microsoft.AspNetCore.Mvc;
using LoginBeckend.DTOs;
using LoginBeckend.Data;
using LoginBeckend.Models;
using Microsoft.AspNetCore.Identity;
namespace LoginBeckend.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();
        private readonly AppDbContext _Context;
        public LoginController(AppDbContext context)
        {
            _Context = context;
        }
        [HttpPost]
        public IActionResult Login([FromBody] LoginRequest model)
        {
            var user = _Context.Users.FirstOrDefault(u => u.Username == model.Username);

            if (user == null)
            {
                return Unauthorized(new { Message = "User not Found with this username" });
            }

            var result = _passwordHasher.VerifyHashedPassword(user, user.Password, model.Password);

            if (result == PasswordVerificationResult.Success)
            {
                return Ok(new { Message = "Login successful" });
            }
            else
            {
                return Unauthorized(new { Message = "Invalid password" });
            }
        }
    }
}
