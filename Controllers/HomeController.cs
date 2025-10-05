using MVCPractice.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCPractice.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.IsDisplay = false;
            Question1 q1 = new Question1();
            return View(q1);
        }
        [HttpPost]
        public ActionResult Index(Question1 q1) { 
            ViewBag.IsDisplay = true;
            q1.Output = q1.FirstName + " " + q1.MiddleName + " " + q1.LastName;

            return View(q1);
        }
    }
}