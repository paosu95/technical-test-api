using System.ComponentModel.DataAnnotations;

namespace TechnicalTest.Dtos
{
    public class CreateEnterpriseDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public long? Nit { get; set; }
        [Required]
        public long Gln { get; set; }
    }
}