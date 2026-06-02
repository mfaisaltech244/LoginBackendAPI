using Microsoft.AspNetCore.Mvc;
using LoginBeckend.Models;
using LoginBeckend.Data;
using LoginBeckend.DTOs;

namespace LoginBeckend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly AppDbContextSqlite _context;

        public BookController(AppDbContextSqlite context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult AddBook([FromBody] BookRequest book)
        {
            _context.Books.Add(new Book
            {
                Title = book.Title,
                Author = book.Author,
                Year = book.Year
            });
            _context.SaveChanges();

            return Ok(new { message = "Book added successfully" });
        }

        [HttpGet]
        public IActionResult GetBooks()
        {
            var books = _context.Books.ToList();
            return Ok(books);
        }


    }
}
