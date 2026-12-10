using Microsoft.AspNetCore.Identity;
using SportSala.BLL.ViewModels;
using SportSala.DAL.Entities;

namespace SportSala.BLL.Services
{
    public class AccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<ServiceResult> RegistrujKorisnikaAsync(RegisterViewModel model)
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                Ime = model.Ime,
                Prezime = model.Prezime,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                var greske = string.Join(" ", result.Errors.Select(e => e.Description));
                return ServiceResult.Greska(greske);
            }

            // Svaki novoregistrovani korisnik dobija ulogu "Korisnik"
            await _userManager.AddToRoleAsync(user, "Korisnik");
            await _signInManager.SignInAsync(user, isPersistent: false);

            return ServiceResult.Ok("Uspešna registracija!");
        }

        public async Task<ServiceResult> PrijaviKorisnikaAsync(LoginViewModel model)
        {
            var result = await _signInManager.PasswordSignInAsync(
                model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                return ServiceResult.Greska("Pogrešan email ili lozinka.");
            }

            return ServiceResult.Ok("Uspešna prijava.");
        }

        public async Task OdjaviKorisnikaAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}