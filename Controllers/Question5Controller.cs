using MVCPractice.Models;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace MVCPractice.Controllers
{
    public class Question5Controller : Controller
    {
        // GET: Question5
        public ActionResult Index()
        {
            ViewBag.Designation = GetDesignation();
            ViewBag.IsDisplay = false;
            Question5 q5 = new Question5 { Designation = "1" };
            return View(q5);
        }

        [HttpPost]
        public ActionResult Index(Question5 q5)
        {
            if (q5.Salary > 80000)
            {
                q5.Bonus = q5.Salary * 0.025f;
            }
            else if (q5.Salary > 50000)
            {
                q5.Bonus = q5.Salary * 0.05f;
            }
            else
            {
                q5.Bonus = q5.Salary * 0.10f; 
            }

            q5.NetSalary = q5.Salary + q5.Bonus;

            var designationList = GetDesignation();
            q5.Designation = designationList.Find(d => d.Value == q5.Designation)?.Text;

            ViewBag.Designation = designationList;
            ViewBag.IsDisplay = true;

            return View(q5);
        }

        private List<SelectListItem> GetDesignation()
        {
            return new List<SelectListItem>()
            {
                new SelectListItem() { Text = "Fresher", Value = "1" },
                new SelectListItem() { Text = "Junior Developer", Value = "2" },
                new SelectListItem() { Text = "Senior Developer", Value = "3" },
                new SelectListItem() { Text = "Team Leader", Value = "4" },
                new SelectListItem() { Text = "Project Manager", Value = "5" }
            };
        }
    }
}
