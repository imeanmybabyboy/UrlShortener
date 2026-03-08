namespace UrlShortener_v1.Models.User
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string RoleName { get; set; } = null!;

        public UserDto(Data.Entities.User user)
        {
            Id = user.Id;
            Name = user.Name;
            RoleName = user.Role.Name;
        }
    }
}
