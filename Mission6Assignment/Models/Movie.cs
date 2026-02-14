using System.ComponentModel.DataAnnotations;

namespace Mission6Assignment.Models
{
    public class Movie
    {
        [Key]
        [Required]
        public int MovieId { get; set; }

        [Required]
        public required string Category { get; set; }

        [Required]
        public required string Title { get; set; }

        [Required]
        public int Year { get; set; }

        [Required]
        public required string Director { get; set; }

        [Required]
        public required string Rating { get; set; }

        public bool Edited { get; set; } // True = Yes, False = No

        public string? LentTo { get; set; } // Optional

        [MaxLength(25)]
        public string? Notes { get; set; } // Optional, Max 25 chars
    }
}
