using LibraryManagement.Models;
using LibraryManagement.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // ===========================
        // REGISTER (GET)
        // ===========================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // ===========================
        // REGISTER (POST)
        // ===========================
        [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Register(RegisterViewModel model)
{
    if (!ModelState.IsValid)
    {
        return View(model);
    }

    var user = new ApplicationUser
    {
        UserName = model.Email,
        Email = model.Email
    };

    var result = await _userManager.CreateAsync(user, model.Password);

    if (result.Succeeded)
    {    
        await _userManager.AddToRoleAsync(user, "Student");
        await _signInManager.SignInAsync(user, isPersistent: false);

        return RedirectToAction("Index", "Home");
    }

    foreach (var error in result.Errors)
    {
        ModelState.AddModelError("", error.Description);
    }

    return View(model);
}

        // ===========================
        // LOGIN (GET)
        // ===========================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // ===========================
        // LOGIN (POST)
        // ===========================
        
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Login(LoginViewModel model)
{
    if (!ModelState.IsValid)
    {
        return Content("ModelState Invalid");
    }

    var user = await _userManager.FindByEmailAsync(model.Email);

    if (user == null)
    {
        return Content("User Not Found");
    }

    var checkPassword = await _userManager.CheckPasswordAsync(user, model.Password);

    if (!checkPassword)
    {
        return Content("Password Incorrect");
    }

    await _userManager.AddToRoleAsync(user, "Student");

    await _signInManager.SignInAsync(user, model.RememberMe);

    return Content("Login Successful");
}

        // ===========================
        // LOGOUT
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction(nameof(Login));
        }

        // ===========================
        // ACCESS DENIED
        // ===========================
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}