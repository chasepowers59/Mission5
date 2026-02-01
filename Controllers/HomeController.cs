using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission5.Models;

namespace Mission5.Controllers // controllers are defaulted to home
{
    public class HomeController : Controller // the first name needs to match 'HomeController'
    {
        public IActionResult Index() // referring to views/home/index
        {
            return View("FanMail"); // If i dont pass anything into view() then it will return index()
        }// this will direct me/send me to the FanMail file in same folder (direcector)

        public IActionResult Privacy() //reviewing to views/home/privacy
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult FanMail()
        {
            return View();
        }
    }
}
