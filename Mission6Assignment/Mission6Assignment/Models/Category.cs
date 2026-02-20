using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Mission6Assignment.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        public required string CategoryName { get; set; }

        public ICollection<Movie>? Movies { get; set; }
    }
}
