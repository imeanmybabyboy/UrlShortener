using ASP_PV411.Models.Rest;

namespace UrlShortener_v1.Services.App
{
    public interface IAppService
    {
        public Task<RestResponse> SignInAsync(HttpRequest httpRequest, HttpResponse httpResponse);
        public Task<RestResponse> SignOutAsync(HttpRequest httpRequest, HttpResponse httpResponse);
        public Task<RestResponse> GetDataAsync(HttpRequest httpRequest);
        public Task<RestResponse> EncodeUrlAsync(HttpRequest httpRequest, string url);
        public Task<RestResponse> RetrieveInitialUrlAsync(HttpRequest httpRequest, string id);
        public Task<RestResponse> DeleteUrlAsync(HttpRequest httpRequest, string id);

    }
}
