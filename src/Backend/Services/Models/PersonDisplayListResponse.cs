using System;

namespace Services.Models
{
    public class PersonDisplayListModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public DateTime? DeathDate { get; set; }
        public string? BirthPlace { get; set; }
        public string? PhotoUrl { get; set; }
        public int? BirthYear => BirthDate?.Year;
        public int? DeathYear => DeathDate?.Year;
        public string DisplayName 
        { 
            get 
            { 
                var years = BirthDate?.Year.ToString() ?? "?";
                var deathYear = DeathDate?.Year.ToString() ?? "";
                return $"{Name} ({years}-{deathYear})".TrimEnd('-', ' ');
            } 
        }
    }

    public class PersonDisplayListResponse
    {
        public IEnumerable<PersonDisplayListModel> Persons { get; set; } = new List<PersonDisplayListModel>();
        public int TotalCount { get; set; }
        public DateTime RetrievedAt { get; set; } = DateTime.UtcNow;
    }
}
