using MVCPractice.Models;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

public class Question4Controller : Controller
{
    // GET: Question4
    public ActionResult Index()
    {
        ViewBag.Division = GetDivisions();
        ViewBag.IsDisplay = false;
        Question4 q4 = new Question4 { Class = "Div-I" };
        return View(q4);
    }

    [HttpPost]
    public ActionResult Index(Question4 q4)
    {
        ViewBag.IsDisplay = true;
        q4.Total = q4.Sub1 + q4.Sub2 + q4.Sub3;
        q4.Percentage = (q4.Total / 300.0f) * 100;
        ViewBag.Division = GetDivisions();
        return View(q4);
    }

    private List<SelectListItem> GetDivisions()
    {
        return new List<SelectListItem>()
        {
            new SelectListItem() { Text = "Div-I", Value = "Div-I" },
            new SelectListItem() { Text = "Div-II", Value = "Div-II" },
            new SelectListItem() { Text = "Div-III", Value = "Div-III" }
        };
    }
}
