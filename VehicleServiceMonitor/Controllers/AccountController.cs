using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using VehicleServiceMonitor.DTOs;
using VehicleServiceMonitor.Models;
using VehicleServiceMonitor.Repositories;

namespace VehicleServiceMonitor.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserRepository _userRepository;

        public AccountController(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegistrationDto dto)
        {
            if (_userRepository.UsernameExists(dto.Username))
            {
                ModelState.AddModelError(
                    "Username",
                    "Username is already in use.");
            }

            if (_userRepository.EmailExists(dto.Email))
            {
                ModelState.AddModelError(
                    "Email",
                    "Email is already registered.");
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            User user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Username = dto.Username,
                Password = dto.Password
            };

            _userRepository.Add(user);

            TempData["SuccessMessage"] =
                "Registration successful. You may now log in.";

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            User? user =
                _userRepository.GetByUsername(dto.Username);

            if (user == null || user.Password != dto.Password)
            {
                ModelState.AddModelError(
                    "",
                    "Incorrect username or password.");

                return View(dto);
            }

            List<Claim> claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.Name,
                    user.Username),

                new Claim(
                    "FullName",
                    user.FirstName + " " + user.LastName)
            };

            ClaimsIdentity identity =
                new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);

            ClaimsPrincipal principal =
                new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToAction(
                "Index",
                "ServiceJob");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }
    }
}