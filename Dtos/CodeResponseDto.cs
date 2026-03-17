namespace TechnicalTest.Dtos
{
    public class CodeResponseDto
    {
        public int Id { get; set; }
        public int OwnerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}