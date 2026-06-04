using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCWebApp.Data;
using MVCWebApp.DTO;
using MVCWebApp.Models;

namespace MVCWebApp.Controllers
{
    public class AuthController(AppDbContext _dbcontext) : Controller
    {
        //private readonly AppDbContext _dbcontext;
        //public AuthController(AppDbContext dbcontext)
        //{ 
        //    _dbcontext = dbcontext;
        //}
        public IActionResult Login()
        {
            ViewBag.SuccessMessage = TempData["SuccessMessage"];
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }

        public async Task<IActionResult> CreateUser(UserDTO userdto)
        {
            if(userdto == null || userdto.Password == null || userdto.UserName == null || userdto.Email == null)
            {
                ViewBag.ErrorMessage = "Please fill the required details";
                return View("Register");
            }
            var existing = await _dbcontext.MVC_Users.FirstOrDefaultAsync(u => u.Email == userdto.Email);
            if(existing == null)
            {
                var user = new User
                {
                    UserName = userdto.UserName,
                    Password = userdto.Password,
                    Email = userdto.Email
                };
                _dbcontext.Add(user);
                await _dbcontext.SaveChangesAsync();

            }
            else
            {
                ViewBag.ErrorMessage = "User with this email already exist";//controller --> view
                return View("Register");
            }
            TempData["SuccessMessage"] = "User created successfully. Please log in";//action to action
                return RedirectToAction("Login");
        }
    }
}
