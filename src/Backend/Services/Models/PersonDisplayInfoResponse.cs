using System;

namespace Services.Models
{
    public class PersonDisplayInfoResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public DateTime? DeathDate { get; set; }
        public string? BirthPlace { get; set; }
        public string? Biography { get; set; }
        public string? PhotoUrl { get; set; }
        public DateTime RetrievedAt { get; set; } = DateTime.UtcNow;
        public int? Age
        {
            get
            {
                if (BirthDate.HasValue)
                {
                    var endDate = DeathDate ?? DateTime.UtcNow;
                    return endDate.Year - BirthDate.Value.Year - 
                           (endDate.DayOfYear < BirthDate.Value.DayOfYear ? 1 : 0);
                }
                return null;
            }
        }
    }
}
