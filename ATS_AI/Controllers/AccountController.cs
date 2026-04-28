using ATS_AI.DTOs;
using ATS_AI.Models;
using ATS_AI.Models.Enum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ATS_AI.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;


        public AccountController(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);

            


            if (user != null)
            {
              
                var result = await _signInManager.PasswordSignInAsync(user,loginDto.Password, isPersistent:false,lockoutOnFailure:false);
                if (result.Succeeded)
                {
                    var role = await _userManager.GetRolesAsync(user);
                    if (role.Contains("Employer"))
                    {
                        return RedirectToAction("Index", "Dashboard");
                    }
                    if (role.Contains("Candidate"))
                    {
                        return RedirectToAction("Index", "CandidateDashboard");
                    }
                    return RedirectToAction("Index", "Home");
                }

            }
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı");

            return View(loginDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}
