namespace UrlShortener_v1.Data.Entities
{
    public class User
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string Name { get; set; } = null!;

        public string Salt { get; set; } = null!;
        public string Dk { get; set; } = null!;

        public string? SessionId { get; set; }
        public DateTime? SessionExpires { get; set; }

        public DateTime RegisteredAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        public Role Role { get; set; } = null!;
        public List<Url> Urls { get; set; } = [];
    }
}
