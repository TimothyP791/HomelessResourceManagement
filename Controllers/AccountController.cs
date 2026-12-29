using HomelessResourceManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HomelessResourceManagement.Controllers
{
    // Inherit from Controller class to handle HTTP requests and responses
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                        {
                            return LocalRedirect(returnUrl);
                        }

                        return RedirectToAction("Index", "Home");   
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Your account is temporarily locked. Please try again later.");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        // Adminstrator-only actions
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public IActionResult CreateStaff()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStaff(
            CreateStaffViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingUser = await _userManager.FindByEmailAsync(
                model.Email);

            if (existingUser != null)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "An account with this email already exists.");

                return View(model);
            }

            var user = new ApplicationUser
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                UserName = model.Email,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(
                user,
                model.Password);

            if (result.Succeeded)
            {
                var roleResult = await _userManager.AddToRoleAsync(
                    user,
                    "Caseworker");

                if (!roleResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user);

                    foreach (var error in roleResult.Errors)
                    {
                        ModelState.AddModelError(
                            string.Empty,
                            error.Description);
                    }

                    return View(model);
                }

                TempData["SuccessMessage"] =
                    "Caseworker account created successfully.";

                return RedirectToAction("CreateStaff");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }
        /* Administrator setup actions UserName:TimP77@gmail.com, Password: Dragonball07!
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> SetupAdministrator()
        {
            var admins = await _userManager.GetUsersInRoleAsync(
                "Administrator");

            if (admins.Count > 0) //If there are already administrators, return a 404 Not Found response
            {
                return NotFound();
            }
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetupAdministrator(
            AdministratorSetupViewModel model)
        {
            var admins = await _userManager.GetUsersInRoleAsync(
                "Administrator");

            if (admins.Count > 0)
            {
                return NotFound();
            }
            if (!ModelState.IsValid) // If the model state is not valid, return the view with the model to display validation errors
            {
                return View(model);
            }
            var user = new ApplicationUser // Create a new ApplicationUser object with the provided model data
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                UserName = model.Email,
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded) // If the user creation failed, add the errors to the model state and return the view with the model to display validation errors
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(model);
            }
            var roleResult = await _userManager.AddToRoleAsync(
                user, "Administrator");

            if (!roleResult.Succeeded) // If adding the user to the Administrator role failed, delete the user and add the errors to the model state, then return the view with the model to display validation errors
            {
                await _userManager.DeleteAsync(user);

                foreach (var error  in roleResult.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty, error.Description);
                }
                return View(model);
            }
            TempData["Success Message"] =
                "Administrator account created successfully. Please log in.";
            return RedirectToAction("Login");
        }*/

    }
}
