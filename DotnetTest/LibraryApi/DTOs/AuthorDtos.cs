using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryApi.DTOs
{
    public class AuthorResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int BooksCount { get; set; }
    }

    public class AuthorDetailResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Biography { get; set; }
        public List<BookShortDto> Books { get; set; } = new();
    }

    public class BookShortDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
    }


    public class CreateUpdateAuthorDto
    {
        [Required(ErrorMessage = "Поле Name є обов'язковим")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Ім'я має бути від 2 до 100 символів")]
        public string Name { get; set; } = string.Empty;

        public string? Biography { get; set; }
    }
}