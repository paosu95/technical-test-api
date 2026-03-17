namespace TechnicalTest.Dtos
{
    public class EnterpriseResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public long? Nit { get; set; }
        public long Gln { get; set; }
        public List<CodeResponseDto> Codes { get; set; } = new();
    }
}