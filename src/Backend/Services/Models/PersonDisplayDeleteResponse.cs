using System;

namespace Services.Models
{
    public class PersonDisplayDeleteResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public DateTime? DeathDate { get; set; }
        public string? BirthPlace { get; set; }
        public DateTime RetrievedAt { get; set; } = DateTime.UtcNow;
        public string WarningMessage { get; set; } = "This action cannot be undone.";
    }
}
