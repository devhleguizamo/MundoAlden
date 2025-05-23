using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace VACASIS_ALDEN.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public ActionResult KeepAlive()
        {
            // Esto no hace nada más que responder OK para mantener la sesión viva
            return new HttpStatusCodeResult(200);
        }
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}