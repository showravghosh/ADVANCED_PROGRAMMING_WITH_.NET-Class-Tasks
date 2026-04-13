using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace LoginDemo.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            var remember = Request.Cookies["rememberMe"];

            if (!string.IsNullOrEmpty(remember) && remember == "true")
            {
                ViewBag.Username = Request.Cookies["username"];
                ViewBag.Password = Request.Cookies["password"];
                ViewBag.Remember = true;
            }
            else
            {
                ViewBag.Username = "";
                ViewBag.Password = "";
                ViewBag.Remember = false;
            }

            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password, bool rememberMe = false)
        {
            if (username == "admin" && password == "admin")
            {
                SetRememberMe(username, password, rememberMe);
                return RedirectToAction("AdminDashboard");
            }
            else if (username == "user" && password == "user")
            {
                SetRememberMe(username, password, rememberMe);
                return RedirectToAction("UserDashboard");
            }
            else
            {
                ViewBag.Error = "Invalid username or password";
                return View();
            }
        }

        public IActionResult AdminDashboard()
        {
            return View();
        }

        public IActionResult UserDashboard()
        {
            return View();
        }

        public IActionResult Logout()
        {
            if (Request.Cookies["rememberMe"] != "true")
            {
                Response.Cookies.Delete("username");
                Response.Cookies.Delete("password");
                Response.Cookies.Delete("rememberMe");
            }

            return RedirectToAction("Login");
        }

        private void SetRememberMe(string username, string password, bool rememberMe)
        {
            if (rememberMe)
            {
                CookieOptions option = new CookieOptions();
                option.Expires = DateTime.Now.AddSeconds(15);

                Response.Cookies.Append("username", username, option);
                Response.Cookies.Append("password", password, option);
                Response.Cookies.Append("rememberMe", "true", option); 
            }
            else
            {
                Response.Cookies.Delete("username");
                Response.Cookies.Delete("password");
                Response.Cookies.Delete("rememberMe"); 
            }
        }
    }
}