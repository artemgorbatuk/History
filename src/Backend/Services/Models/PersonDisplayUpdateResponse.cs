using System;

namespace Services.Models
{
    public class PersonDisplayUpdateResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public DateTime? DeathDate { get; set; }
        public string? BirthPlace { get; set; }
        public string? Biography { get; set; }
        public string? PhotoUrl { get; set; }
        public DateTime RetrievedAt { get; set; } = DateTime.UtcNow;
    }
}
