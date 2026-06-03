using Microsoft.AspNetCore.Mvc;

namespace MVCWebApp.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
