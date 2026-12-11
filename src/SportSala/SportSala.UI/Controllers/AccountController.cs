using Microsoft.AspNetCore.Mvc;
using SportSala.BLL.Services;
using SportSala.BLL.ViewModels;

namespace SportSala.UI.Controllers
{
    public class AccountController : Controller
    {
        private readonly AccountService _accountService;

        public AccountController(AccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var rezultat = await _accountService.RegistrujKorisnikaAsync(model);
            if (!rezultat.Uspesno)
            {
                ModelState.AddModelError("", rezultat.Poruka);
                return View(model);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var rezultat = await _accountService.PrijaviKorisnikaAsync(model);
            if (!rezultat.Uspesno)
            {
                ModelState.AddModelError("", rezultat.Poruka);
                return View(model);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _accountService.OdjaviKorisnikaAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}