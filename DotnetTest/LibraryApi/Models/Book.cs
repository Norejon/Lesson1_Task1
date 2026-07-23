using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public int Year { get; set; }

        public int AuthorId { get; set; }

        public Author? Author { get; set; }
    }
}