using System.Diagnostics;
using FavBookWebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace FavBookWebApp.Controllers
{
    public class HomeController : Controller
    {

        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            SetSession("id", Guid.NewGuid().ToString());
            if (User.Identity.IsAuthenticated)
            {
                SetCookies("userName", User.Identity.Name);
                SetSession("username", User.Identity.Name);
            }
            else
            {
                SetCookies("userName", "guest");
                SetSession("username", "guest");
            }
            SetCookies("broswerName", Request.Headers["User-Agent"].ToString());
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


        public IActionResult SetCookies(string cookieName, string cookieValue)
        {
            CookieOptions options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(15), 
                HttpOnly = true,
                
            Secure = true,
                SameSite = SameSiteMode.Strict
               
            };
            Response.Cookies.Append(cookieName, cookieValue, options);
            return Ok("Cookies has been set.");
        }

        public IActionResult SetSession(string key, string value)
        {
            // Set session value
            HttpContext.Session.SetString(key, value);
            return RedirectToAction("Index");
        }
    }
}
