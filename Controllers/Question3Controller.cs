using System;
using System.Web.Mvc;

namespace MVCPractice.Controllers
{
    public class Question3Controller : Controller
    {
        // GET: Question3
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(int num, string operation)
        {
            ViewBag.num = num;
            string output = "";
            ViewBag.SelectedOperation = operation;

            switch (operation)
            {
                case "OddEven":
                    output = (num % 2 == 0) ? "Even" : "Odd";
                    break;

                case "PosNeg":
                    output = (num >= 0) ? "Positive" : "Negative";
                    break;

                case "Square":
                    output = (num * num).ToString();
                    break;

                case "Factorial":
                    if (num < 0)
                    {
                        output = "Factorial not defined for negative numbers";
                    }
                    else
                    {
                        long fact = 1;
                        for (int i = 1; i <= num; i++)
                        {
                            fact *= i;
                        }
                        output = fact.ToString();
                    }
                    break;

                default:
                    output = "Invalid Operation";
                    break;
            }

            ViewBag.Output = output;
            return View();
        }
    }
}