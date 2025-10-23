namespace Services.Models
{
    public class PersonDeleteResponse
    {
        public int Id { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime DeletedAt { get; set; }
    }
}
