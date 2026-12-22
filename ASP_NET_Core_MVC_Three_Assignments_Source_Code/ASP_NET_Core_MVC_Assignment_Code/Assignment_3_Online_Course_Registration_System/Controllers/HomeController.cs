using Microsoft.AspNetCore.Mvc;
namespace Assignment_3_Online_Course_Registration_System.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
