using Microsoft.EntityFrameworkCore;
using SportSala.BLL.ViewModels;
using SportSala.DAL;
using SportSala.DAL.Entities;

namespace SportSala.BLL.Services
{
    public class TerminService
    {
        private readonly AppDbContext _context;

        public TerminService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TerminViewModel>> VratiSlobodneTermineAsync(int? salaId = null)
        {
            var query = _context.Termini
                .Include(t => t.Sala)
                .Where(t => t.Status == StatusTermina.Slobodan && t.DatumIVremePocetka > DateTime.Now);

            if (salaId.HasValue && salaId.Value > 0)
            {
                query = query.Where(t => t.SalaId == salaId.Value);
            }

            var termini = await query.OrderBy(t => t.DatumIVremePocetka).ToListAsync();

            return termini.Select(t => new TerminViewModel
            {
                Id = t.Id,
                SalaId = t.SalaId,
                SalaNaziv = t.Sala.Naziv,
                TipSporta = t.Sala.TipSporta,
                SalaSlikaUrl = t.Sala.SlikaUrl,
                KapacitetIgraca = t.Sala.KapacitetIgraca,
                DatumIVremePocetka = t.DatumIVremePocetka,
                TrajanjeUMinutima = t.TrajanjeUMinutima,
                Status = t.Status.ToString(),
                IzracunataCena = Math.Round(t.Sala.CenaPoSatu * (t.TrajanjeUMinutima / 60m), 2)
            }).ToList();
        }

        public async Task<List<TerminViewModel>> VratiSveTermineZaAdminaAsync()
        {
            var termini = await _context.Termini
                .Include(t => t.Sala)
                .OrderByDescending(t => t.DatumIVremePocetka)
                .ToListAsync();

            return termini.Select(t => new TerminViewModel
            {
                Id = t.Id,
                SalaId = t.SalaId,
                SalaNaziv = t.Sala.Naziv,
                TipSporta = t.Sala.TipSporta,
                DatumIVremePocetka = t.DatumIVremePocetka,
                TrajanjeUMinutima = t.TrajanjeUMinutima,
                Status = t.Status.ToString(),
                IzracunataCena = Math.Round(t.Sala.CenaPoSatu * (t.TrajanjeUMinutima / 60m), 2)
            }).ToList();
        }

        public async Task<ServiceResult> KreirajTerminAsync(TerminViewModel model)
        {
            if (model.DatumIVremePocetka <= DateTime.Now)
            {
                return ServiceResult.Greska("Termin mora biti zakazan u budućnosti.");
            }

            var noviKraj = model.DatumIVremePocetka.AddMinutes(model.TrajanjeUMinutima);

            // Provera preklapanja sa postojećim terminima u istoj sali
            var postojeciTermini = await _context.Termini
                .Where(t => t.SalaId == model.SalaId && t.Status != StatusTermina.Otkazan)
                .ToListAsync();

            bool preklapanje = postojeciTermini.Any(t =>
            {
                var krajPostojeceg = t.DatumIVremePocetka.AddMinutes(t.TrajanjeUMinutima);
                return model.DatumIVremePocetka < krajPostojeceg && noviKraj > t.DatumIVremePocetka;
            });

            if (preklapanje)
            {
                return ServiceResult.Greska("U izabranoj sali već postoji termin koji se preklapa sa ovim vremenom.");
            }

            var termin = new Termin
            {
                SalaId = model.SalaId,
                DatumIVremePocetka = model.DatumIVremePocetka,
                TrajanjeUMinutima = model.TrajanjeUMinutima,
                Status = StatusTermina.Slobodan
            };

            _context.Termini.Add(termin);
            await _context.SaveChangesAsync();

            return ServiceResult.Ok("Novi slobodan termin je uspešno kreiran.");
        }

        public async Task<ServiceResult> ObrisiTerminAsync(int id)
        {
            var termin = await _context.Termini.FindAsync(id);
            if (termin == null) return ServiceResult.Greska("Termin nije pronađen.");

            if (termin.Status == StatusTermina.Zauzet)
            {
                return ServiceResult.Greska("Ne možete obrisati termin koji je korisnik već rezervisao.");
            }

            _context.Termini.Remove(termin);
            await _context.SaveChangesAsync();
            return ServiceResult.Ok("Termin je obrisan.");
        }
    }
}