using ASP_PV411.Models.Rest;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using UrlShortener_v1.Models.User;
using UrlShortener_v1.Services.App;

namespace UrlShortener_v1.Controllers
{
    public class UserController : Controller
    {
        private readonly IAppService _appService;

        public UserController(IAppService appService)
        {
            _appService = appService;
        }

        [HttpPost]
        public async Task<JsonResult> ApiSignIn()
        {
            var result = await _appService.SignInAsync(Request, Response);

            return Json(result);
        }

        [HttpPost]
        public async Task<JsonResult> ApiSignOutAsync()
        {
            var result = await _appService.SignOutAsync(Request, Response);

            return Json(result);
        }
    }
}
