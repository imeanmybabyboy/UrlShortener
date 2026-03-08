using ASP_PV411.Models.Rest;
using ASP_Starbucks.Services.Kdf;
using Azure;
using Azure.Core;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.NetworkInformation;
using System.Text;
using UrlShortener_v1.Data;
using UrlShortener_v1.Data.Entities;
using UrlShortener_v1.Services.UrlShortener;

namespace UrlShortener_v1.Services.App
{
    public class AppService : IAppService
    {
        private readonly string Service = "UrlShortener";

        private readonly DataAccessor _dataAccessor;
        private readonly IKdfService _kdfService;

        private const string MissingAuthorizationHeaderError = "Missing Authorization header";
        private const string InvalidAuthorizationSchemeError = "Invalid Authorization scheme";
        private const string CredentialsError = "Invalid or empty Credentials";
        private const string AuthorizationFormatError = "Invalid Authorization format";
        private const string InvalidUserPasswordFormat = "Invalid user-pass format";
        private const string InvalidCredentialsError = "The username or password you entered is not valid. Please try again";

        public AppService(DataAccessor dataAccessor, IKdfService kdfService)
        {
            _dataAccessor = dataAccessor;
            _kdfService = kdfService;
        }

        private async Task<Data.Entities.User?> TryGetUserBySessionIdAsync(HttpRequest httpRequest)
        {
            if (httpRequest.Cookies.TryGetValue("sessionId", out string? sessionId))
            {
                return await _dataAccessor.GetUserBySessionIdAsync(sessionId);
            }

            return null;
        }

        public async Task<RestResponse> SignInAsync(HttpRequest httpRequest, HttpResponse httpResponse)
        {
            object? result = null;

            var sessionResponse = await TryGetUserBySessionIdAsync(httpRequest);
            if (sessionResponse != null)
            {
                result = new Models.User.UserDto(sessionResponse);
            }

            RestStatus status = RestStatus.Ok;

            if (result == null)
            {
                try
                {
                    string authHeader = httpRequest.Headers.Authorization!;

                    if (string.IsNullOrEmpty(authHeader))
                        throw new Exception(MissingAuthorizationHeaderError);

                    string scheme = "Basic ";

                    if (!authHeader.StartsWith(scheme))
                        throw new Exception(InvalidAuthorizationSchemeError);

                    string basicCredentials = authHeader[scheme.Length..];

                    if (basicCredentials.Length <= 3)
                        throw new Exception(CredentialsError);

                    string userPass;

                    try
                    {
                        userPass = Encoding.UTF8.GetString(Convert.FromBase64String(basicCredentials));
                    }
                    catch (Exception)
                    {
                        throw new Exception(AuthorizationFormatError);
                    }

                    string[] parts = userPass.Split(':', 2);

                    if (parts.Length != 2)
                        throw new Exception(InvalidUserPasswordFormat);

                    string name = parts[0].ToLower().Trim();
                    string password = parts[1];

                    var user = await _dataAccessor.GetUserByNameAsync(name);

                    string dk = user != null
                        ? _kdfService.Dk(password, user.Salt)
                        : _kdfService.Dk(password, "dummy-salt-32-chars-long-xxxx");

                    if (user == null || dk != user.Dk)
                        throw new Exception(InvalidCredentialsError);

                    string sessionId = Guid.NewGuid().ToString();
                    await _dataAccessor.SetSessionAsync(user, sessionId);
                    SetCookies(httpResponse, sessionId);

                    result = new Models.User.UserDto(user);
                }
                catch (Exception ex)
                {
                    result = ex.Message;
                    status = RestStatus.Unauthorized;
                }
            }

            return new RestResponse()
            {
                Status = status,
                Meta = new()
                {
                    Service = Service,
                    ServerTime = DateTime.Now.Ticks,
                    Cache = 0,
                    DataType = result == null ? "null" : "object",
                    Method = httpRequest.Method,
                    Path = httpRequest.Path,
                    Resouce = "User Login"
                },
                Data = result,
            };
        }

        private void SetCookies(HttpResponse httpResponse, string sessionId)
        {
            httpResponse.Cookies.Append(
                "sessionId",
                sessionId,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Expires = DateTimeOffset.UtcNow.AddDays(7)
                });
        }

        public async Task<RestResponse> SignOutAsync(HttpRequest httpRequest, HttpResponse httpResponse)
        {
            object? result = null;

            if (httpRequest.Cookies.TryGetValue("sessionId", out string? sessionId))
            {
                await _dataAccessor.RemoveSessionAsync(sessionId);
                result = "Successfully logged out!";
            }
            httpResponse.Cookies.Delete("sessionId");

            RestResponse restResponse = new()
            {
                Meta = new()
                {
                    Service = Service,
                    ServerTime = DateTime.Now.Ticks,
                    Cache = 0,
                    DataType = result == null ? "null" : "object",
                    Method = httpRequest.Method,
                    Path = httpRequest.Path,
                    Resouce = "User Logout"
                },
                Data = result,
            };
            return restResponse;
        }

        public async Task<RestResponse> GetDataAsync(HttpRequest httpRequest)
        {
            object? result = null;
            RestStatus status = RestStatus.Ok;

            try
            {
                result = await _dataAccessor.GetUrlsAsync();
            }
            catch (Exception ex)
            {
                result = ex.Message;
                status = RestStatus.NotFound;
            }

            RestResponse restResponse = new()
            {
                Status = status,
                Meta = new()
                {
                    Service = Service,
                    ServerTime = DateTime.Now.Ticks,
                    Cache = 0,
                    DataType = result == null ? "null" : "object",
                    Method = httpRequest.Method,
                    Path = httpRequest.Path,
                    Resouce = "Url Table View"
                },
                Data = result
            };

            return restResponse;
        }

        public async Task<RestResponse> EncodeUrlAsync(HttpRequest httpRequest, string url)
        {
            RestStatus status = RestStatus.Ok;
            bool urlExists = await _dataAccessor.UrlExists(url);

            if (urlExists)
            {
                status = RestStatus.Conflict;
            }
            else
            {
                Data.Entities.User? user = null;

                if (httpRequest.Cookies.TryGetValue("sessionId", out string? sessionId))
                {
                    user = await _dataAccessor.GetUserBySessionIdAsync(sessionId);
                }

                if (user != null)
                {
                    var entity = new Url
                    {
                        UserId = user.Id,
                        Initial = url,
                        CreatedAt = DateTime.Now,
                    };
                    await _dataAccessor.CreateNewUrlAsync(httpRequest, entity);
                }
            }

            object? result = await _dataAccessor.GetUrlsAsync();

            RestResponse restResponse = new()
            {
                Status = status,
                Meta = new()
                {
                    Service = Service,
                    ServerTime = DateTime.Now.Ticks,
                    Cache = 0,
                    DataType = result == null ? "null" : "object",
                    Method = httpRequest.Method,
                    Path = httpRequest.Path,
                    Resouce = "Url Table View"
                },
                Data = result
            };

            return restResponse;
        }

        public async Task<RestResponse> RetrieveInitialUrlAsync(HttpRequest httpRequest, string id)
        {
            RestStatus status = RestStatus.Ok;
            object? result = null;

            try
            {
                result = await _dataAccessor.GetUrlById(id);
            }
            catch (Exception ex)
            {
                result = ex.Message;
                status = RestStatus.NotFound;
            }

            RestResponse restResponse = new()
            {
                Status = status,
                Meta = new()
                {
                    Service = Service,
                    ServerTime = DateTime.Now.Ticks,
                    Cache = 0,
                    DataType = result == null ? "null" : "object",
                    Method = httpRequest.Method,
                    Path = httpRequest.Path,
                    Resouce = "Navigate to Url"
                },
                Data = result
            };

            return restResponse;
        }

        public async Task<RestResponse> DeleteUrlAsync(HttpRequest httpRequest, string id)
        {
            RestStatus status = RestStatus.Ok;
            object? result = null;

            try
            {
                result = "Marked as deleted!";
                await _dataAccessor.DeleteUrlById(id);
            }
            catch (Exception ex)
            {
                result = ex.Message;
                status = RestStatus.BadRequest;
            }

            RestResponse restResponse = new()
            {
                Status = status,
                Meta = new()
                {
                    Service = Service,
                    ServerTime = DateTime.Now.Ticks,
                    Cache = 0,
                    DataType = result == null ? "null" : "object",
                    Method = httpRequest.Method,
                    Path = httpRequest.Path,
                    Resouce = "Delete url"
                },
                Data = result
            };

            return restResponse;
        }
    }
}