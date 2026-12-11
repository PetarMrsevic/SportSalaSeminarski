using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SportSala.BLL.Services;
using SportSala.BLL.ViewModels;

namespace SportSala.UI.Controllers
{
    public class TerminController : Controller
    {
        private readonly TerminService _terminService;
        private readonly SalaService _salaService;

        public TerminController(TerminService terminService, SalaService salaService)
        {
            _terminService = terminService;
            _salaService = salaService;
        }

        public async Task<IActionResult> Slobodni(int? salaId)
        {
            var sale = await _salaService.VratiSveSaleAsync();
            ViewBag.Sale = new SelectList(sale, "Id", "Naziv", salaId);

            var termini = await _terminService.VratiSlobodneTermineAsync(salaId);
            return View(termini);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Upravljanje()
        {
            var termini = await _terminService.VratiSveTermineZaAdminaAsync();
            return View(termini);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var sale = await _salaService.VratiSveSaleAsync();
            ViewBag.Sale = new SelectList(sale, "Id", "Naziv");
            return View(new TerminViewModel());
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(TerminViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var sale = await _salaService.VratiSveSaleAsync();
                ViewBag.Sale = new SelectList(sale, "Id", "Naziv", model.SalaId);
                return View(model);
            }

            var rezultat = await _terminService.KreirajTerminAsync(model);
            if (!rezultat.Uspesno)
            {
                ModelState.AddModelError("", rezultat.Poruka);
                var sale = await _salaService.VratiSveSaleAsync();
                ViewBag.Sale = new SelectList(sale, "Id", "Naziv", model.SalaId);
                return View(model);
            }

            TempData["Uspeh"] = rezultat.Poruka;
            return RedirectToAction(nameof(Upravljanje));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var rezultat = await _terminService.ObrisiTerminAsync(id);
            if (rezultat.Uspesno)
                TempData["Uspeh"] = rezultat.Poruka;
            else
                TempData["Greska"] = rezultat.Poruka;

            return RedirectToAction(nameof(Upravljanje));
        }
    }
}