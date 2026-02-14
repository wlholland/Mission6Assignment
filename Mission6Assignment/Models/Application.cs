using System.ComponentModel.DataAnnotations;

namespace Mission6Assignment.Models
{
    public class Application
    {
        [Key]
        public int ApplicationId { get; set; }

        [Required]
        public required string FirstName { get; set; }
    }
}
