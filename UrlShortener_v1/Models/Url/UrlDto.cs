namespace UrlShortener_v1.Models.Url
{
    public class UrlDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = null!;
        public string Initial { get; set; } = null!;
        public string? Shortened { get; set; } = null!;
        public string? Code { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        public UrlDto() { }
    }
}
