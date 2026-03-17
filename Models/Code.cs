using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechnicalTest.Models
{
    public class Code
    {
        public int Id { get; set; }

        public int OwnerId { get; set; }

        [ForeignKey("OwnerId")]
        public Enterprise Owner { get; set; } = null!;

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}