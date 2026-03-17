using System.ComponentModel.DataAnnotations;

namespace TechnicalTest.Models
{
    public class Enterprise
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public long? Nit { get; set; }

        [Required]
        public long Gln { get; set; }

        public ICollection<Code> Codes { get; set; } = new List<Code>();
    }
}