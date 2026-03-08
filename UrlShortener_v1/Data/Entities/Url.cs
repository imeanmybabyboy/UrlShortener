namespace UrlShortener_v1.Data.Entities
{
    public class Url
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Initial { get; set; } = null!;
        public string? Shortened { get; set; } = null!;
        public string? Code { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        public User User { get; set; } = null!;
    }
}
