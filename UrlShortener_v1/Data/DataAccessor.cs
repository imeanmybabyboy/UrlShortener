using Microsoft.AspNetCore.Connections;
using Microsoft.EntityFrameworkCore;
using UrlShortener_v1.Services.UrlShortener;

namespace UrlShortener_v1.Data
{
    public class DataAccessor(DataContext dataContext)
    {
        public async Task<Data.Entities.User?> GetUserByNameAsync(string name)
        {
            var user = await dataContext.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Name == name && u.DeletedAt == null);
            return user;
        }

        public async Task<Data.Entities.User?> GetUserBySessionIdAsync(string sessionId)
        {
            return await dataContext.Users
                .Include(u => u.Role)
                .AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    u.SessionId == sessionId &&
                    u.SessionExpires > DateTime.UtcNow &&
                    u.DeletedAt == null);
        }

        public async Task SetSessionAsync(Data.Entities.User user, string sessionId)
        {
            user.SessionId = sessionId;
            user.SessionExpires = DateTime.UtcNow.AddDays(7);
            await dataContext.SaveChangesAsync();
        }

        public async Task RemoveSessionAsync(string sessionId)
        {
            await dataContext.Users
                .Where(u => u.SessionId == sessionId)
                .ExecuteUpdateAsync(s =>
                    s.SetProperty(u => u.SessionId, (string?)null).SetProperty(u => u.SessionExpires, (DateTime?)null));
        }

        public async Task<List<Models.Url.UrlDto>> GetUrlsAsync()
        {
            return await dataContext.Urls
                .AsNoTracking()
                .Include(u => u.User)
                .Select(u => new Models.Url.UrlDto
                {
                    Id = u.Id,
                    UserId = u.UserId,
                    UserName = u.User.Name,
                    Initial = u.Initial,
                    Shortened = u.Shortened,
                    Code = u.Code,
                    CreatedAt = u.CreatedAt,
                    DeletedAt = u.DeletedAt,
                })
                .ToListAsync();
        }

        public async Task CreateNewUrlAsync(HttpRequest httpRequest, Data.Entities.Url entity)
        {
            await dataContext.Urls
                .AddAsync(entity);
            await dataContext.SaveChangesAsync();

            string code = UrlShortenerService.Encode(entity.Id);
            entity.Code = code;

            string shortUrl = $"{httpRequest.Scheme}://{httpRequest.Host}/{code}";
            entity.Shortened = shortUrl;

            await dataContext.SaveChangesAsync();
        }

        public async Task<bool> UrlExists(string url)
        {
            return await dataContext.Urls
                .AsNoTracking()
                .AnyAsync(u => u.Initial == url);
        }

        public async Task<string?> GetUrlById(string id)
        {
            return await dataContext.Urls
                .AsNoTracking()
                .Where(u => u.Id.ToString() == id)
                .Select(u => u.Initial)
                .FirstOrDefaultAsync();
        }

        public async Task DeleteUrlById(string id)
        {
            await dataContext.Urls
                .Where(u => u.Id.ToString() == id && u.DeletedAt == null)
                    .ExecuteUpdateAsync(s =>
                    s.SetProperty(u => u.DeletedAt, DateTime.Now));
        }
    }

}
