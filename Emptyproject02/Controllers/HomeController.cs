using Emptyproject02.Models;
using Microsoft.AspNetCore.Mvc;

namespace Emptyproject02.Controllers
{
    public class HomeController : Controller
    {        //baseUrl/Home/Index
        public IActionResult index()
        {
            return View();
            // return View("hamada");//view named as hamada
            // return View("hamada",new Movie());//view named as hamada ,with model
            // return View(new Movie()); //=> view named as Index ,with model
            // return View(); //=> view named as Index

        }
        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult AboutUs()
        {
            return View();
        }
        public IActionResult ContactUs()
        {
            return View();
        }

        }
}
 