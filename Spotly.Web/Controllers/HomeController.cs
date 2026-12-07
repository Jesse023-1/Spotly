using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Spotly.Models;

namespace Spotly.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [Route("/Home/Status/{code:int}")]
        public IActionResult Status(int code)
        {
            Response.StatusCode = code;
            return code == StatusCodes.Status404NotFound ? View("NotFound") : View("Error", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }
}
