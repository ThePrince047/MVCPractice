using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCPractice.Controllers
{
    public class Question2Controller : Controller
    {
        // GET: Question2
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Index(int num1, int num2)
        {
            ViewBag.num1 = num1;
            ViewBag.num2 = num2;
            switch(Request.Form["operation"])
            {
                case "Add":
                    ViewBag.Output = "Addition : " + (num1 + num2);
                    break;
                case "Sub":
                    ViewBag.Output = "Substraction : " + ( num1 - num2 );
                    break;
                case "Mul":
                    ViewBag.Output = "Multiplication : " + (num1 * num2);
                    break;
                case "Div":
                    if (num2 != 0)
                        ViewBag.Output = "Division : " + (double)num1 / num2;
                    else
                        ViewBag.Output = "Cannot divide by zero";
                    break;
                default:
                    ViewBag.Output = "Invalid operation";
                    break;
            }
            return View();
        }
    }
}