using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using UrlShortener_v1.Models;
using UrlShortener_v1.Services.App;

namespace UrlShortener_v1.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAppService _appService;

        public HomeController(IAppService appService)
        {
            _appService = appService;
        }


        [HttpGet]
        public async Task<JsonResult> ApiGetDataAsync()
        {
            var result = await _appService.GetDataAsync(Request);

            return Json(result);
        }

        [HttpPost]
        public async Task<JsonResult> EncodeUrlAsync([FromBody] string url)
        {
            var result = await _appService.EncodeUrlAsync(Request, url);

            return Json(result);
        }

        [HttpPost]
        public async Task<JsonResult> NavigateAsync([FromBody] string id)
        {
            var result = await _appService.RetrieveInitialUrlAsync(Request, id);

            return Json(result);
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteUrlAsync([FromBody] string id)
        {
            var result = await _appService.DeleteUrlAsync(Request, id);
 
            return Json(result);
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
