using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthorsController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Отримати список усіх авторів
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuthorResponseDto>>> GetAuthors()
        {
            // Використовуємо Select для мапінгу Entity -> DTO. 
            // EF Core сам зробить SQL-запит з підрахунком COUNT() для книг!
            var authors = await _context.Authors
                .Select(a => new AuthorResponseDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    BooksCount = a.Books.Count
                })
                .ToListAsync();

            return Ok(authors);
        }

        /// <summary>
        /// Отримати одного автора разом зі списком його книг
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<AuthorDetailResponseDto>> GetAuthor(int id)
        {
            var author = await _context.Authors
                .Include(a => a.Books) // Підтягуємо пов'язані книги
                .FirstOrDefaultAsync(a => a.Id == id);

            if (author == null)
            {
                // Вимога: повертати 404 із зрозумілим повідомленням
                return NotFound(new { Message = $"Автора з ID {id} не знайдено." });
            }

            // Мапимо в детальну DTO
            var response = new AuthorDetailResponseDto
            {
                Id = author.Id,
                Name = author.Name,
                Biography = author.Biography,
                Books = author.Books.Select(b => new BookShortDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Year = b.Year
                }).ToList()
            };

            return Ok(response);
        }

        /// <summary>
        /// Створити нового автора
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<AuthorDetailResponseDto>> CreateAuthor([FromBody] CreateUpdateAuthorDto dto)
        {
            // Валідація запускається автоматично завдяки атрибутам на DTO та [ApiController]

            var author = new Author
            {
                Name = dto.Name,
                Biography = dto.Biography
            };

            _context.Authors.Add(author);
            await _context.SaveChangesAsync(); // Зберігаємо в БД

            var response = new AuthorDetailResponseDto
            {
                Id = author.Id,
                Name = author.Name,
                Biography = author.Biography
            };

            // Повертаємо 201 Created та URL для отримання створеного ресурсу
            return CreatedAtAction(nameof(GetAuthor), new { id = author.Id }, response);
        }

        /// <summary>
        /// Оновити дані автора
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuthor(int id, [FromBody] CreateUpdateAuthorDto dto)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null)
            {
                return NotFound(new { Message = $"Автора з ID {id} не знайдено." });
            }

            // Оновлюємо поля
            author.Name = dto.Name;
            author.Biography = dto.Biography;

            await _context.SaveChangesAsync();
            return NoContent(); // 204 No Content - успіх, але тіла відповіді немає
        }

        /// <summary>
        /// Видалити автора
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null)
            {
                return NotFound(new { Message = $"Автора з ID {id} не знайдено." });
            }

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync(); // Через CASCADE DELETE книги також зникнуть

            return NoContent();
        }
    }
}