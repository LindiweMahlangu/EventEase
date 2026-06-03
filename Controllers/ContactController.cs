using Microsoft.AspNetCore.Mvc;

namespace EventEase.Controllers
{
    public class ContactController : Controller
    {
        private readonly string Email = "HelpDesk@EventEase.co.za";
        private readonly string Telephone = "033 879 5629";
        public IActionResult Index()
        {
            ViewData["EmailAddress"] = Email;
            ViewBag.Telephone = Telephone;

            return View();
        }
    }
}
