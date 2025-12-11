using Emptyproject02.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.TagHelpers;

namespace Emptyproject02.Controllers
{
    public class MoviesController : Controller
    {
        //baseURL /Movies/Index
        //public string Index()
        //{
        //    return "Hello from  Index!";
        //}

        #region EX01
        // baseURL /Movies/GetMovie? Id = 10 & name = ABC
        //[HttpGet]
        //public ContentResult GetMovie(int? id, string name)
        //{
        //    ContentResult result = new ContentResult();
        //    result.Content = $"Movie ID: {id} , Name : {name}";
        //    result.ContentType = "text/html";
        //    result.StatusCode = 600;
        //    return result;
        //    // return  $"Movie ID: {id} , Name : {name}";
        //}
        #endregion
        //[HttpGet]
        //public IActionResult GetMovie(int? id, string name)
        //{
        //    //Id = 0 => Bad Request
        //    //Id < 10 => Not Found
        //    //Id >= 10 =>Movie
        //    if(id == 0)
        //    {
        //        //Bad Request
        //        return  BadRequest();  
        //    }else if (id < 10)
        //    {
        //        //Not Found
        //        return NotFound();
        //    }
        //    else
        //    {
        //        //Movie
        //        return Content($"Movie ID: {id} , Name : {name}" );
        //    }
        //}
        ////baseURL/Movies/TestRedirect 
        //public IActionResult TestRedirect()
        //{return RedirectToRoute("Default", new { controller = "Movies", action = "GetMovie", Id = 10, name = "hamada" });
        //    //return RedirectToAction(nameof(GetMovie), "Movies", new {Id = 10 , name  ="hamada"});
        //}
        ////baseURL/Movies/TestModelBinding
        //[HttpGet]
        //public IActionResult TestModelBinding([FromRoute]int Id ,string Name)
        //{
        //    return Content($"Hello {Name} your Id: {Id}");
        //}
        //[HttpGet]
        //public IActionResult AddMovie(int Id ,Movie movie , string Title )
        //{
        //   if (movie == null) 
        //   {
        //        return BadRequest();
        //   }
        //    return Content($"Movie ID: {movie.Id} ,Title : {movie.Title}");
        //}
        //public IActionResult TestCollection(int[] arr)
        //{
        //    return Content("Test");
        //}

    }
}
 