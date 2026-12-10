using Microsoft.EntityFrameworkCore;
using SportSala.BLL.ViewModels;
using SportSala.DAL;
using SportSala.DAL.Entities;

namespace SportSala.BLL.Services
{
    public class SalaService
    {
        private readonly AppDbContext _context;

        public SalaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<SalaViewModel>> VratiSveSaleAsync()
        {
            var sale = await _context.Sale
                .Include(s => s.Termini)
                    .ThenInclude(t => t.Rezervacija)
                        .ThenInclude(r => r!.Recenzija)
                .ToListAsync();

            return sale.Select(s =>
            {
                var ocene = s.Termini
                    .Where(t => t.Rezervacija?.Recenzija != null)
                    .Select(t => t.Rezervacija!.Recenzija!.Ocena)
                    .ToList();

                return new SalaViewModel
                {
                    Id = s.Id,
                    Naziv = s.Naziv,
                    TipSporta = s.TipSporta,
                    KapacitetIgraca = s.KapacitetIgraca,
                    CenaPoSatu = s.CenaPoSatu,
                    Opis = s.Opis,
                    SlikaUrl = s.SlikaUrl,
                    ProsecnaOcena = ocene.Any() ? Math.Round(ocene.Average(), 1) : 0,
                    BrojSlobodnihTermina = s.Termini.Count(t => t.Status == StatusTermina.Slobodan && t.DatumIVremePocetka > DateTime.Now)
                };
            }).ToList();
        }

        public async Task<SalaViewModel?> VratiSaluPoIdAsync(int id)
        {
            var s = await _context.Sale.FindAsync(id);
            if (s == null) return null;

            return new SalaViewModel
            {
                Id = s.Id,
                Naziv = s.Naziv,
                TipSporta = s.TipSporta,
                KapacitetIgraca = s.KapacitetIgraca,
                CenaPoSatu = s.CenaPoSatu,
                Opis = s.Opis,
                SlikaUrl = s.SlikaUrl
            };
        }

        public async Task KreirajSaluAsync(SalaViewModel model)
        {
            var sala = new Sala
            {
                Naziv = model.Naziv,
                TipSporta = model.TipSporta,
                KapacitetIgraca = model.KapacitetIgraca,
                CenaPoSatu = model.CenaPoSatu,
                Opis = model.Opis,
                SlikaUrl = model.SlikaUrl
            };

            _context.Sale.Add(sala);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IzmeniSaluAsync(SalaViewModel model)
        {
            var sala = await _context.Sale.FindAsync(model.Id);
            if (sala == null) return false;

            sala.Naziv = model.Naziv;
            sala.TipSporta = model.TipSporta;
            sala.KapacitetIgraca = model.KapacitetIgraca;
            sala.CenaPoSatu = model.CenaPoSatu;
            sala.Opis = model.Opis;
            if (!string.IsNullOrWhiteSpace(model.SlikaUrl))
            {
                sala.SlikaUrl = model.SlikaUrl;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ServiceResult> ObrisiSaluAsync(int id)
        {
            var sala = await _context.Sale
                .Include(s => s.Termini)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sala == null) return ServiceResult.Greska("Sala nije pronađena.");

            if (sala.Termini.Any(t => t.Status == StatusTermina.Zauzet && t.DatumIVremePocetka > DateTime.Now))
            {
                return ServiceResult.Greska("Nije moguće obrisati salu koja ima aktivne buduće rezervacije.");
            }

            _context.Sale.Remove(sala);
            await _context.SaveChangesAsync();
            return ServiceResult.Ok("Sala je uspešno obrisana.");
        }
    }
}