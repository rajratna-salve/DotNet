using Microsoft.AspNetCore.Mvc;
namespace Assignment_1_Employee_Management_System.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
