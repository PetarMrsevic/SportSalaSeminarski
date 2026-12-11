using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportSala.BLL.Services;
using SportSala.BLL.ViewModels;
using System.Security.Claims;

namespace SportSala.UI.Controllers
{
    [Authorize]
    public class RezervacijaController : Controller
    {
        private readonly RezervacijaService _rezervacijaService;

        public RezervacijaController(RezervacijaService rezervacijaService)
        {
            _rezervacijaService = rezervacijaService;
        }

        private string GetTrenutniKorisnikId() =>
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        [Authorize(Roles = "Korisnik")]
        [HttpGet]
        public async Task<IActionResult> Zakazi(int terminId)
        {
            var model = await _rezervacijaService.PripremiRezervacijuAsync(terminId);
            if (model == null)
            {
                TempData["Greska"] = "Izabrani termin više nije dostupan.";
                return RedirectToAction("Slobodni", "Termin");
            }
            return View(model);
        }

        [Authorize(Roles = "Korisnik")]
        [HttpPost]
        public async Task<IActionResult> Zakazi(KreirajRezervacijuViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var rezultat = await _rezervacijaService.PotvrdiRezervacijuAsync(model, GetTrenutniKorisnikId());
            if (!rezultat.Uspesno)
            {
                ModelState.AddModelError("", rezultat.Poruka);
                return View(model);
            }

            TempData["Uspeh"] = rezultat.Poruka;
            return RedirectToAction(nameof(MojeRezervacije));
        }

        [Authorize(Roles = "Korisnik")]
        public async Task<IActionResult> MojeRezervacije()
        {
            var lista = await _rezervacijaService.VratiRezervacijeKorisnikaAsync(GetTrenutniKorisnikId());
            return View(lista);
        }

        [Authorize(Roles = "Korisnik")]
        [HttpPost]
        public async Task<IActionResult> Otkazi(int id)
        {
            var rezultat = await _rezervacijaService.OtkaziRezervacijuAsync(id, GetTrenutniKorisnikId());
            if (rezultat.Uspesno)
                TempData["Uspeh"] = rezultat.Poruka;
            else
                TempData["Greska"] = rezultat.Poruka;

            return RedirectToAction(nameof(MojeRezervacije));
        }

        [Authorize(Roles = "Korisnik")]
        [HttpGet]
        public IActionResult Oceni(int rezervacijaId, string salaNaziv)
        {
            return View(new RecenzijaViewModel { RezervacijaId = rezervacijaId, SalaNaziv = salaNaziv });
        }

        [Authorize(Roles = "Korisnik")]
        [HttpPost]
        public async Task<IActionResult> Oceni(RecenzijaViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var rezultat = await _rezervacijaService.DodajRecenzijuAsync(model, GetTrenutniKorisnikId());
            if (!rezultat.Uspesno)
            {
                TempData["Greska"] = rezultat.Poruka;
                return RedirectToAction(nameof(MojeRezervacije));
            }

            TempData["Uspeh"] = rezultat.Poruka;
            return RedirectToAction(nameof(MojeRezervacije));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SveRezervacije()
        {
            var lista = await _rezervacijaService.VratiSveRezervacijeZaAdminaAsync();
            return View(lista);
        }
    }
}