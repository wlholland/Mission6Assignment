using System.ComponentModel.DataAnnotations;

namespace Mission6Assignment.Models
{
    public class Application
    {
        [Key]
        [Required]
        public int ApplicationId { get; set; }
        public required string FirstName { get; set; }
    }
}
