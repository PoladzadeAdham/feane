using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace feane.Controllers
{
    [Authorize(Roles ="Member,Admin")]
    public class HomeController : Controller
    {
       
        public IActionResult Index()
        {
            return View();
        }

    }
}
