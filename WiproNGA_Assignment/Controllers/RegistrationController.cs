using Microsoft.AspNetCore.Mvc;
using WiproNGA_Assignment.Models;

namespace WiproNGA_Assignment.Controllers
{
    public class RegistrationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(UserRegistration model)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Message = "Registration Successful";
            }

            return View(model);
        }
    }
}