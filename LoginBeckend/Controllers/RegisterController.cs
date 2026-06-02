using Microsoft.AspNetCore.Mvc;
using LoginBeckend.DTOs;
using LoginBeckend.Data;
using LoginBeckend.Models;
using Microsoft.AspNetCore.Identity;
namespace LoginBeckend.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RegisterController : ControllerBase
    {
        private readonly PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();

        private readonly AppDbContext _context;

        public RegisterController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult Register([FromBody] RegisterRequest model)
        {

            var user = new User
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Username = model.Username,
                Age = model.Age,
                Email = model.Email
            };
            if (model.Password != null)
            {
                user.Password = _passwordHasher.HashPassword(user, model.Password);
            }

            _context.Users.Add(user);
            _context.SaveChanges();
            return Ok(new { message = "User registered successfully" });
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _context.Users.ToList();
            return Ok(users);
        }
    }
}
