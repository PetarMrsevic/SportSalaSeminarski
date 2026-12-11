using Microsoft.AspNetCore.Mvc;
using SportSala.BLL.Services;

namespace SportSala.UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly SalaService _salaService;
        private readonly RezervacijaService _rezervacijaService;

        public HomeController(SalaService salaService, RezervacijaService rezervacijaService)
        {
            _salaService = salaService;
            _rezervacijaService = rezervacijaService;
        }

        public async Task<IActionResult> Index()
        {
            var sale = await _salaService.VratiSveSaleAsync();
            return View(sale);
        }

        public async Task<IActionResult> DetaljiSale(int id)
        {
            var sala = await _salaService.VratiSaluPoIdAsync(id);
            if (sala == null) return NotFound();

            ViewBag.Recenzije = await _rezervacijaService.VratiRecenzijeZaSaluAsync(id);
            return View(sala);
        }
    }
}