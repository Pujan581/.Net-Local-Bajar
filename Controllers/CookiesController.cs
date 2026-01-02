using Microsoft.AspNetCore.Mvc;

namespace LocalBazar.Controllers;

public class CookiesController : Controller
{
    // GET
    public IActionResult SetCookie()
    {
        CookieOptions option = new CookieOptions()
        {
            Expires = DateTime.Now.AddDays(1),
            HttpOnly = true

        };
        var Username = "JohnDoe";
        Response.Cookies.Append("UserName", Username, option);
        return Content("Cookie Set");
    }
    public IActionResult GetCookie()
    {
        var cookieValue = Request.Cookies["UserName"];
        return Content($"Cookie Value: {cookieValue}");
    }
    public IActionResult DeleteCookie()
    {
        Response.Cookies.Delete("UserName");
        return Content("Cookie Deleted");
    }
    
}