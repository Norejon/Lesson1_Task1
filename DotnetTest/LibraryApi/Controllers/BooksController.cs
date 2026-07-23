using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<BooksController> _logger; // Додаємо логер

        public BooksController(AppDbContext context, ILogger<BooksController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Отримати список книг з фільтрацією, пагінацією та сортуванням
        /// </summary>
        /// <param name="authorId">Фільтр за ID автора</param>
        /// <param name="page">Номер сторінки (починаючи з 1)</param>
        /// <param name="pageSize">Кількість елементів на сторінці</param>
        /// <param name="sortBy">Поле для сортування (title або year)</param>
        /// <param name="desc">Сортування у зворотвному порядку (true/false)</param>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookResponseDto>>> GetBooks(
            [FromQuery] int? authorId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool desc = false)
        {
            _logger.LogInformation("Отримано запит на отримання списку книг. Сторінка: {Page}, Розмір: {PageSize}", page, pageSize);

            var query = _context.Books
                .Include(b => b.Author)
                .AsQueryable();

            // 1. Фільтрація за authorId
            if (authorId.HasValue)
            {
                query = query.Where(b => b.AuthorId == authorId.Value);
            }

            // 2. Сортування
            if (!string.IsNullOrEmpty(sortBy))
            {
                query = sortBy.ToLower() switch
                {
                    "title" => desc ? query.OrderByDescending(b => b.Title) : query.OrderBy(b => b.Title),
                    "year" => desc ? query.OrderByDescending(b => b.Year) : query.OrderBy(b => b.Year),
                    _ => query.OrderBy(b => b.Id)
                };
            }
            else
            {
                query = query.OrderBy(b => b.Id);
            }

            // 3. Пагінація[cite: 1]
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var books = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BookResponseDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Year = b.Year,
                    AuthorId = b.AuthorId,
                    AuthorName = b.Author != null ? b.Author.Name : string.Empty
                })
                .ToListAsync();

            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookResponseDto>> GetBook(int id)
        {
            var book = await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                _logger.LogWarning("Книгу з ID {Id} не знайдено.", id);
                return NotFound(new { Message = $"Книгу з ID {id} не знайдено." });
            }

            var response = new BookResponseDto
            {
                Id = book.Id,
                Title = book.Title,
                Year = book.Year,
                AuthorId = book.AuthorId,
                AuthorName = book.Author != null ? book.Author.Name : string.Empty
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<BookResponseDto>> CreateBook([FromBody] CreateUpdateBookDto dto)
        {
            var authorExists = await _context.Authors.AnyAsync(a => a.Id == dto.AuthorId);
            if (!authorExists)
            {
                _logger.LogWarning("Спроба створити книгу для неіснуючого автора з ID {AuthorId}", dto.AuthorId);
                return BadRequest(new { Message = $"Автора з ID {dto.AuthorId} не існує. Неможливо створити книгу." });
            }

            var book = new Book
            {
                Title = dto.Title,
                Year = dto.Year,
                AuthorId = dto.AuthorId
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Успішно створено нову книгу з ID {BookId} ('{Title}')", book.Id, book.Title);

            await _context.Entry(book).Reference(b => b.Author).LoadAsync();

            var response = new BookResponseDto
            {
                Id = book.Id,
                Title = book.Title,
                Year = book.Year,
                AuthorId = book.AuthorId,
                AuthorName = book.Author?.Name ?? string.Empty
            };

            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] CreateUpdateBookDto dto)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                _logger.LogWarning("Спроба оновити неіснуючу книгу з ID {Id}", id);
                return NotFound(new { Message = $"Книгу з ID {id} не знайдено." });
            }

            var authorExists = await _context.Authors.AnyAsync(a => a.Id == dto.AuthorId);
            if (!authorExists)
            {
                return BadRequest(new { Message = $"Автора з ID {dto.AuthorId} не існує." });
            }

            book.Title = dto.Title;
            book.Year = dto.Year;
            book.AuthorId = dto.AuthorId;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Книгу з ID {Id} успішно оновлено.", id);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                _logger.LogWarning("Спроба видалити неіснуючу книгу з ID {Id}", id);
                return NotFound(new { Message = $"Книгу з ID {id} не знайдено." });
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Книгу з ID {Id} видалено.", id);

            return NoContent();
        }
    }
}