namespace Services.Models
{
    public class PersonCreateRequest
    {
        public string Name { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public DateTime? DeathDate { get; set; }
        public string? BirthPlace { get; set; }
        public string? Biography { get; set; }
        public string? PhotoUrl { get; set; }
    }
}
