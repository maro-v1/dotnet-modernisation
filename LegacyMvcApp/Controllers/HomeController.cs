using System.Web.Mvc;

namespace LegacyMvcApp.Controllers
{
    [AllowAnonymous] // Allow anonymous access to home page for demo purposes
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Title = "Legacy .NET Framework 4.8 MVC Application";
            ViewBag.Message = "This is an example demonstrating legacy configuration anti-patterns.";

            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "This application demonstrates configuration anti-patterns found in legacy .NET Framework applications.";

            return View();
        }
    }
}
