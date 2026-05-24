using Microsoft.AspNetCore.Mvc;
using WiproNGA_Assignment.Models;

namespace WiproNGA_Assignment.Controllers
{
    public class FeedbackController : Controller
    {
        private static List<Feedback> list = new();

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Feedback model)
        {
            if (ModelState.IsValid)
            {
                list.Add(model);
                return RedirectToAction("List");
            }

            return View(model);
        }

        public IActionResult List()
        {
            return View(list);
        }
    }
}