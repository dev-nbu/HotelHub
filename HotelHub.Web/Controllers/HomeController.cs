using HotelHub.Data.Models.Auth;
using HotelHub.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HotelHub.Web.Controllers {
    public class HomeController : Controller {
        public IActionResult Index() {
            // admin
            if (User.IsInRole(Roles.Admin))
                return RedirectToAction("Index", "Hotels", new { area = "Admin" });

            return View();
        }

        public IActionResult Privacy() {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
