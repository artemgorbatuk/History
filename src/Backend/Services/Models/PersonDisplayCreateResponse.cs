using System;

namespace Services.Models
{
    public class PersonDisplayCreateResponse
    {
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
        public string DefaultName { get; set; } = "New Person";
    }
}
