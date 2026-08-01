using Microsoft.AspNetCore.Mvc;
using PlaylistApp.Models.DTOs;

namespace PlaylistApp.Controllers
{
    public class AuthController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginDto());
        }

        [HttpPost]
        public IActionResult Login(LoginDto dto)
        {
            if (dto.Username == "Justine" && dto.Password == "1234")
            {
                HttpContext.Session.SetString("UserSession", dto.Username);

                return RedirectToAction("Index", "Playlist");
            }

            ModelState.AddModelError("", "Invalid Username or Password");

            return View(dto);
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}