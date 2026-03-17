using System.ComponentModel.DataAnnotations;

namespace TechnicalTest.Dtos
{
    public class CreateCodeDto
    {
        [Required]
        public int OwnerId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}