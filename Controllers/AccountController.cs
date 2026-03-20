using _8bits.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace _8bits.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }

        public IActionResult Register()         //displays registration page.
        {
            if (signInManager.IsSignedIn(User))         //if user is signed in, redirect to home page.
            {
                return RedirectToAction("Index", "Home");
            }

            return View();              //return registration view.
        }

        [HttpPost]
        public async Task<IActionResult> Register(Register register)            //method to deal with registration form.
        {
            if(signInManager.IsSignedIn(User))
            {
                return RedirectToAction("Index", "Home");
            }


            if (!ModelState.IsValid)        //checks to see if model is valid.
            {
                return View(register);      //returns with errors.
            }

            
            var user = new ApplicationUser()        //create a new user.
            {
                FirstName = register.FirstName,
                LastName = register.LastName,
                UserName = register.Email, 
                Email = register.Email,
                PhoneNumber = register.PhoneNumber,
                CreatedAt = DateTime.Now,
            };

            var result = await userManager.CreateAsync(user, register.Password);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, "client");               //assigns the user with the client role.
                LogEvents.LogToFile("title", "Successful Registration.");

                await signInManager.SignInAsync(user, false);

                return RedirectToAction("Index", "Home");
            }
            foreach (var error in result.Errors)                //adds errors to model state and logs it.
            {
                ModelState.AddModelError("", error.Description);
                LogEvents.LogToFile("", error.Description);
            }
            return View(register);
        }

        public async Task<IActionResult> Logout()       //method to handle logging out.
        {
            if (signInManager.IsSignedIn(User))
            {
                await signInManager.SignOutAsync();
                LogEvents.LogToFile("title", "User has logged out.");
            }

            return RedirectToAction("Index", "Home");
        }


        public IActionResult Login()        //method to show login page.
        {
            if (signInManager.IsSignedIn(User))
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(Login login)     //method to take in login submission.
        {
            if (signInManager.IsSignedIn(User))
            {
                return RedirectToAction("Index", "Home");
            }


            if (!ModelState.IsValid)
            {
                return View(login);
            }

            var result = await signInManager.PasswordSignInAsync(login.Email, login.Password, login.RememberMe, false); //tries to log user with provided details.

            if (result.Succeeded)
            {
                LogEvents.LogToFile("title", "User has successfully Signed in.");
                return RedirectToAction("Index", "Home");
                
            }
            else
            {
                ViewBag.ErrorMessage = "Invalid login attempt.";
            }

            return View(login);
        }

    }
}
