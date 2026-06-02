using Microsoft.AspNetCore.Mvc;
using LoginBeckend.DTOs;
using LoginBeckend.Data;
using LoginBeckend.Models;
using Microsoft.EntityFrameworkCore;
namespace LoginBeckend.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RegisterController : ControllerBase
    {
        private readonly AppDbContext _context;
        public RegisterController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult Register([FromBody] RegisterRequest model)
        {
            _context.Users.Add(new User
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Username = model.Username,
                Email = model.Email,
                Password = model.Password
            });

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
