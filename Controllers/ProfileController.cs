using _8bits.Models;
using _8bits.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection;
using System.Security.Cryptography;

using Microsoft.EntityFrameworkCore.Query; 

namespace _8bits.Controllers
    {
        public class ProfileController : Controller
        {
            private readonly UserManager<ApplicationUser> userManager;
            private readonly ApplicationDbContext context;
            private readonly IDataProtector _protector;
            private readonly IDataProtectionProvider _dataProtectionProvider;

        public ProfileController(UserManager<ApplicationUser> userManager, ApplicationDbContext context, IDataProtectionProvider dataProtectionProvider)
            {
                this.userManager = userManager;
                this.context = context;
                _protector = dataProtectionProvider.CreateProtector("PaymentProtector");
                _dataProtectionProvider = dataProtectionProvider;
        }

            public async Task<IActionResult> Index()                //return profile page if user is signed in.
            {
            var appUser = await userManager.GetUserAsync(User);
            if (appUser == null)
            {
                return NotFound("User does not exist. :(");
            }
            return View(appUser);
            }
        public async Task<IActionResult> UpdateProfile()            //return form for personal information of user.
            {
                var user = await userManager.GetUserAsync(User);
                if (user == null)
                {
                    return NotFound("User does not exist. :(");
                }
                var profile = new Profile
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                };

                return View(profile);
            }

        public async Task<IActionResult> UpdatePassword()               //return form to change password.
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound("User does not exist. :(");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePassword(ChangePassword model)       //changes users password.
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound("User does not exist. :(");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var passwordCheck = await userManager.CheckPasswordAsync(user, model.PasswordOld);
            if (!passwordCheck)
            {
                ModelState.AddModelError("PasswordOld", "Current password is incorrect.");
                return View(model);
            }

            if (model.Password.Length < 6)
            {
                ModelState.AddModelError("Password", "New Password must be at least 6 characters long.");
            }

            if (!model.Password.Any(char.IsDigit))
            {
                ModelState.AddModelError("Password", "New Password must contain at least one digit ('0'-'9').");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var passwordResult = await userManager.ChangePasswordAsync(user, model.PasswordOld, model.Password);
            if (passwordResult.Succeeded)
            {
                return RedirectToAction("Index"); 
            }

            foreach (var error in passwordResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [HttpPost]
            public async Task<IActionResult> UpdateProfile(Profile model)       //updates personal info.
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var user = await userManager.GetUserAsync(User);

                if (user == null)
                {
                    return NotFound("User does not exist. :(");
                }

                 if (!string.IsNullOrEmpty(model.FirstName) && model.FirstName != user.FirstName)
                {
                    user.FirstName = model.FirstName;
                }

                if (!string.IsNullOrEmpty(model.LastName) && model.LastName != user.LastName)
                {
                    user.LastName = model.LastName;
                }

                if (model.PhoneNumber != user.PhoneNumber)
                {
                    user.PhoneNumber = model.PhoneNumber;
                }

                if (!string.IsNullOrEmpty(model.Email) && model.Email != user.Email)
                {
                    user.Email = model.Email;
                    user.UserName = model.Email;
                    user.NormalizedEmail = model.Email.ToUpper();
                    user.NormalizedUserName = model.Email.ToUpper();
                }
             
                var updateResult = await userManager.UpdateAsync(user);

                if (updateResult.Succeeded)
                {
                    return RedirectToAction("Index");
                }
              
                foreach (var error in updateResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return RedirectToAction("Index");

        }
        public async Task<IActionResult> AddressInfo()                  //shows address info.
        {
            var appUser = await userManager.GetUserAsync(User);
            if (appUser == null)
            {
                return NotFound("User does not exist. :(");
            }

            var address = await GetAddressByUserId(appUser.Id);
            return View(address);
        }
        public async Task<IActionResult> UpdateAddress()            //show address info form.
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound("User does not exist. :(");
            }

            var address = await GetAddressByUserId(user.Id);

            if (address == null)
            {
                return View(new Address());
            }
            return View(address);        
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAddress(Address model)       //update address info.
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound("User does not exist. :(");
            }

            var existingAddress = await GetAddressByUserId(user.Id);
            if (existingAddress == null)
            {
                var newAddress = new Address
                {
                    Country = model.Country,
                    County = model.County,
                    City = model.City,
                    Street = model.Street,
                    PostCode = model.PostCode,
                    UserId = user.Id
                };
                context.Address.Add(newAddress);
            }
            else
            {
                existingAddress.Country = model.Country;
                existingAddress.County = model.County;
                existingAddress.City = model.City;
                existingAddress.Street = model.Street;
                existingAddress.PostCode = model.PostCode;

                context.Address.Update(existingAddress);
            }
            await context.SaveChangesAsync();

            return RedirectToAction("AddressInfo");            
        }
        private async Task<Address?> GetAddressByUserId(string userId)      //gets address id by the user id.
        {
            if (string.IsNullOrEmpty(userId))
            {
                return null; 
            }

            return await context.Address.FirstOrDefaultAsync(a => a.UserId == userId);
        }
        public async Task<IActionResult> PaymentInfo()                  
        {
            var appUser = await userManager.GetUserAsync(User);
            if (appUser == null)
            {
                return NotFound("User does not exist. :(");
            }
            var payment = await GetPaymentByUserId(appUser.Id);
            if (payment == null)
            {
                return View();
            }

            if (_protector != null && !string.IsNullOrEmpty(payment.CardNumber))
            {
                try
                {
                    var decryptedCardNumber = _protector.Unprotect(payment.CardNumber);
                    payment.UnencryptedCardNumber = $"**** **** **** {decryptedCardNumber[^4..]}";
                }
                catch (CryptographicException)
                {
                    payment.UnencryptedCardNumber = "Unable to display card number";
                    
                }
            }

            return View(payment);
        }

        public async Task<IActionResult> UpdatePayment()
        {
            var appUser = await userManager.GetUserAsync(User);
            if (appUser == null)
            {
                return NotFound("User does not exist. :(");
            }

            var payment = await GetPaymentByUserId(appUser.Id);

            if (payment == null)
            {
                return View(new Payment(_protector));
            }

            payment.ClearData();

            return View(payment);
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePayment(Payment model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound("User does not exist. :(");
            }

            var existingPayment = await GetPaymentByUserId(user.Id);
            if (existingPayment == null)
            {
                var newPayment = new Payment(_protector)
                {
                    UserId = user.Id,
                    FullName = model.FullName,
                    PaymentAddress = model.PaymentAddress,
                    ExpirationMonth = model.ExpirationMonth,
                    ExpirationYear = model.ExpirationYear,
                    UnencryptedCardNumber = model.UnencryptedCardNumber, 
                    UnencryptedCvc = model.UnencryptedCvc
                };

                newPayment.EncryptDetails();

                context.Payment.Add(newPayment);
                LogEvents.LogToFile("title", "New Payment Successdfully Added.");
            }
            else
            {
                existingPayment.InitializeProtector(_dataProtectionProvider);
                existingPayment.FullName = model.FullName;
                existingPayment.PaymentAddress = model.PaymentAddress;
                existingPayment.ExpirationMonth = model.ExpirationMonth;
                existingPayment.ExpirationYear = model.ExpirationYear;
                existingPayment.UnencryptedCardNumber = model.UnencryptedCardNumber;
                existingPayment.UnencryptedCvc = model.UnencryptedCvc;

                existingPayment.EncryptDetails();

                context.Payment.Update(existingPayment);
            }
            await context.SaveChangesAsync();
            LogEvents.LogToFile("title", "Payment Successfully Updated.");
            return RedirectToAction("PaymentInfo");
        }

            private async Task<Payment?> GetPaymentByUserId(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return null;
            }

            return await context.Payment.FirstOrDefaultAsync(a => a.UserId == userId);
        }
    }
    }

