using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace SimulationBilet10.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
       
    }
}
