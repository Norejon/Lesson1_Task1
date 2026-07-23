using System.ComponentModel.DataAnnotations;

namespace LibraryApi.DTOs
{
    public class BookResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public int AuthorId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
    }

    public class CreateUpdateBookDto
    {
        [Required(ErrorMessage = "Поле Title є обов'язковим")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Назва книги має містити від 1 до 200 символів")]
        public string Title { get; set; } = string.Empty;

        [Range(1450, 2100, ErrorMessage = "Рік видання має бути в межах від 1450 до 2100")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Поле AuthorId є обов'язковим")]
        public int AuthorId { get; set; }
    }
}