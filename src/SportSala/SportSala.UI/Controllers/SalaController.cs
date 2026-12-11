using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportSala.BLL.Services;
using SportSala.BLL.ViewModels;

namespace SportSala.UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SalaController : Controller
    {
        private readonly SalaService _salaService;

        public SalaController(SalaService salaService)
        {
            _salaService = salaService;
        }

        public async Task<IActionResult> Index()
        {
            var sale = await _salaService.VratiSveSaleAsync();
            return View(sale);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(SalaViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            await _salaService.KreirajSaluAsync(model);
            TempData["Uspeh"] = "Nova sala je uspešno dodata.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var sala = await _salaService.VratiSaluPoIdAsync(id);
            if (sala == null) return NotFound();
            return View(sala);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(SalaViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var uspesno = await _salaService.IzmeniSaluAsync(model);
            if (!uspesno) return NotFound();

            TempData["Uspeh"] = "Podaci o sali su izmenjeni.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var rezultat = await _salaService.ObrisiSaluAsync(id);
            if (rezultat.Uspesno)
                TempData["Uspeh"] = rezultat.Poruka;
            else
                TempData["Greska"] = rezultat.Poruka;

            return RedirectToAction(nameof(Index));
        }
    }
}