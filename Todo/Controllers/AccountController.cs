using Microsoft.AspNetCore.Mvc;
using Todo.Service;

namespace Todo.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ICookieService _cookieService;

        public AccountController(IAuthService authService, ICookieService cookieService)
        {
            _authService = authService;
            _cookieService = cookieService;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (_authService.Login(username, password, HttpContext))
            {
                return RedirectToAction("Index", "Todo");
            }
            ViewBag.Error = "Invalid credentials";
            return View();
        }

        public IActionResult Logout()
        {
            _cookieService.Set("LastLogout", DateTime.Now.ToString("g"), 30, HttpContext);
            _authService.Logout(HttpContext);
            return RedirectToAction("Login");
        }
    }
}
