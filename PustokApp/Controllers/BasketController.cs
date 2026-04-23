using Microsoft.AspNetCore.Mvc;

namespace PustokApp.Controllers
{
    public class BasketController : Controller
    {
        //localstorage,cookie,session
        //cookie=> acarini da, deyerini de clientin brauzerinde saxlayir
        //session=> acarini clientin brauzerinde saxlayir, deyerini serverde saxlayir
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult SetCookie()
        {
            Response.Cookies.Append("name", "Pustok", new() { MaxAge = TimeSpan.FromMinutes(1) });
            return Content("Cookie set");
        }
        //cookie response ile yazilir, request ile oxunur (run olunur)
        public IActionResult GetCookie()
        {
            var name = Request.Cookies["name"];
            return Content(name);
        }

        public IActionResult SetSession()
        {
            HttpContext.Session.SetString("name", "Pustok");
            return Content("Session set");
        }   

        public IActionResult GetSession()
            {
                var name = HttpContext.Session.GetString("name");
                return Content(name);
        }
    }

}
