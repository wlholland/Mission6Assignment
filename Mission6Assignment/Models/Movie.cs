using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission6Assignment.Models
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }

        // CategoryId is nullable in the existing SQLite DB; map as a nullable FK
        public int? CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category? Category { get; set; }

        [Required]
        public required string Title { get; set; }

        [Required]
        [Range (1888, 9999, ErrorMessage = "Year must be 1888 or later")]
        public int Year { get; set; }

        // DB contains NULLs for these columns; allow null in the CLR model
        public string? Director { get; set; }

        public string? Rating { get; set; }

        [Required]
        public bool Edited { get; set; } // True = Yes, False = No

        public string? LentTo { get; set; } // Optional

        [Required]
        public bool CopiedToPlex { get; set; } // True = Yes, False = No

        [MaxLength(25)]
        public string? Notes { get; set; } // Optional, Max 25 chars
    }
}
