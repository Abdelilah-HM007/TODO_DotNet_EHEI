using Microsoft.AspNetCore.Mvc;
using Todo.Service;

namespace Todo.Controllers
{
    public class ThemeController : Controller
    {
        private readonly ICookieService _cookieService;

        public ThemeController(ICookieService cookieService)
        {
            _cookieService = cookieService;
        }

        public IActionResult Switch()
        {
            var currentTheme = _cookieService.Get("Theme", HttpContext);
            var newTheme = currentTheme == "bg-dark" ? "bg-light" : "bg-dark";
            
            _cookieService.Set("Theme", newTheme, 30, HttpContext);

            // Redirect back to home or referer
            return RedirectToAction("Index", "Todo");
        }
    }
}
