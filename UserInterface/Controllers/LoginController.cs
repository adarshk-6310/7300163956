using ConnectAPI.Model;
using Humanizer;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
using System.Security.Claims;

namespace UserInterface.Controllers
{
    public class LoginController : Controller
    {
        private readonly ILogger<LoginController> _logger;

        public LoginController(ILogger<LoginController> logger)
        {
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            await Task.Delay(0);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequest login)
        {
            if (!ModelState.IsValid)
            {
                return View(login);
            }
            var fakeUserStore = new List<LoginRequest>
            {
                new LoginRequest { Email = "Pawan@gmail.com", UserName="Pawan", Password = "pawan12", Id = 1 },
                new LoginRequest { Email = "Alice@gmail.com", UserName="Alice", Password = "alice123", Id =2 }
            };
            var user = fakeUserStore
                .FirstOrDefault(u => u.Email == login.Email && u.Password == login.Password);


            if (user == null)
            {
                ModelState.AddModelError("", "Email or Password is incorrect");
                return View(login);
            }

            // Create claims
            var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(ClaimTypes.Email, user.Email)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            // Sign in the user
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);

            // Redirect to home
            return RedirectToAction("Index", "Home");       
        }

    }
}
