using Microsoft.AspNetCore.Mvc;
using MVC1.Models;
using System.Diagnostics;

namespace MVC1.Controllers
{
    public class HomeController : Controller
    {
        //Actions we can perform on the HomeController
        //should GET requests from the user and return a response to the user
        //object member methods that return IActionResult or a derived type
        public IActionResult Index()
        {
            return View();
        }
        //[nonAction] attribute can be used to mark methods that should not be treated as actions.
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
