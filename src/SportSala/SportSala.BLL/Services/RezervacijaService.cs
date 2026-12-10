using Microsoft.EntityFrameworkCore;
using SportSala.BLL.ViewModels;
using SportSala.DAL;
using SportSala.DAL.Entities;

namespace SportSala.BLL.Services
{
    public class RezervacijaService
    {
        private readonly AppDbContext _context;

        public RezervacijaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<KreirajRezervacijuViewModel?> PripremiRezervacijuAsync(int terminId)
        {
            var termin = await _context.Termini
                .Include(t => t.Sala)
                .FirstOrDefaultAsync(t => t.Id == terminId && t.Status == StatusTermina.Slobodan);

            if (termin == null || termin.DatumIVremePocetka <= DateTime.Now) return null;

            return new KreirajRezervacijuViewModel
            {
                TerminId = termin.Id,
                SalaNaziv = termin.Sala.Naziv,
                TipSporta = termin.Sala.TipSporta,
                DatumIVremePocetka = termin.DatumIVremePocetka,
                TrajanjeUMinutima = termin.TrajanjeUMinutima,
                UkupnaCena = Math.Round(termin.Sala.CenaPoSatu * (termin.TrajanjeUMinutima / 60m), 2),
                MaksimalnoIgraca = termin.Sala.KapacitetIgraca,
                BrojIgraca = Math.Min(10, termin.Sala.KapacitetIgraca)
            };
        }

        public async Task<ServiceResult> PotvrdiRezervacijuAsync(KreirajRezervacijuViewModel model, string korisnikId)
        {
            var termin = await _context.Termini
                .Include(t => t.Sala)
                .FirstOrDefaultAsync(t => t.Id == model.TerminId);

            if (termin == null || termin.Status != StatusTermina.Slobodan)
            {
                return ServiceResult.Greska("Izabrani termin više nije slobodan.");
            }

            if (termin.DatumIVremePocetka <= DateTime.Now)
            {
                return ServiceResult.Greska("Nije moguće rezervisati termin koji je već počeo.");
            }

            if (model.BrojIgraca > termin.Sala.KapacitetIgraca)
            {
                return ServiceResult.Greska($"Maksimalan kapacitet ove sale je {termin.Sala.KapacitetIgraca} igrača.");
            }

            var ukupnaCena = Math.Round(termin.Sala.CenaPoSatu * (termin.TrajanjeUMinutima / 60m), 2);

            var rezervacija = new Rezervacija
            {
                TerminId = termin.Id,
                KorisnikId = korisnikId,
                DatumRezervacije = DateTime.Now,
                BrojIgraca = model.BrojIgraca,
                UkupnaCena = ukupnaCena,
                Napomena = model.Napomena
            };

            termin.Status = StatusTermina.Zauzet;

            _context.Rezervacije.Add(rezervacija);
            await _context.SaveChangesAsync();

            return ServiceResult.Ok("Termin je uspešno rezervisan!");
        }

        public async Task<List<RezervacijaPrikazViewModel>> VratiRezervacijeKorisnikaAsync(string korisnikId)
        {
            var rezervacije = await _context.Rezervacije
                .Include(r => r.Termin)
                    .ThenInclude(t => t.Sala)
                .Include(r => r.Recenzija)
                .Where(r => r.KorisnikId == korisnikId)
                .OrderByDescending(r => r.Termin.DatumIVremePocetka)
                .ToListAsync();

            return rezervacije.Select(r => new RezervacijaPrikazViewModel
            {
                Id = r.Id,
                TerminId = r.TerminId,
                SalaNaziv = r.Termin.Sala.Naziv,
                TipSporta = r.Termin.Sala.TipSporta,
                DatumIVremePocetka = r.Termin.DatumIVremePocetka,
                TrajanjeUMinutima = r.Termin.TrajanjeUMinutima,
                BrojIgraca = r.BrojIgraca,
                UkupnaCena = r.UkupnaCena,
                Napomena = r.Napomena,
                MozeOtkazati = r.Termin.DatumIVremePocetka > DateTime.Now.AddHours(12),
                ImaRecenziju = r.Recenzija != null
            }).ToList();
        }

        public async Task<List<RezervacijaPrikazViewModel>> VratiSveRezervacijeZaAdminaAsync()
        {
            var rezervacije = await _context.Rezervacije
                .Include(r => r.Termin)
                    .ThenInclude(t => t.Sala)
                .Include(r => r.Korisnik)
                .OrderByDescending(r => r.Termin.DatumIVremePocetka)
                .ToListAsync();

            return rezervacije.Select(r => new RezervacijaPrikazViewModel
            {
                Id = r.Id,
                TerminId = r.TerminId,
                SalaNaziv = r.Termin.Sala.Naziv,
                TipSporta = r.Termin.Sala.TipSporta,
                DatumIVremePocetka = r.Termin.DatumIVremePocetka,
                TrajanjeUMinutima = r.Termin.TrajanjeUMinutima,
                BrojIgraca = r.BrojIgraca,
                UkupnaCena = r.UkupnaCena,
                Napomena = r.Napomena,
                KorisnikImePrezime = $"{r.Korisnik.Ime} {r.Korisnik.Prezime}",
                KorisnikEmail = r.Korisnik.Email ?? ""
            }).ToList();
        }

        public async Task<ServiceResult> OtkaziRezervacijuAsync(int rezervacijaId, string korisnikId)
        {
            var rezervacija = await _context.Rezervacije
                .Include(r => r.Termin)
                .FirstOrDefaultAsync(r => r.Id == rezervacijaId && r.KorisnikId == korisnikId);

            if (rezervacija == null) return ServiceResult.Greska("Rezervacija nije pronađena.");

            if (rezervacija.Termin.DatumIVremePocetka <= DateTime.Now.AddHours(12))
            {
                return ServiceResult.Greska("Otkazivanje je moguće najkasnije 12 sati pre početka termina.");
            }

            // Vraćamo termin u slobodne termine
            rezervacija.Termin.Status = StatusTermina.Slobodan;
            _context.Rezervacije.Remove(rezervacija);

            await _context.SaveChangesAsync();
            return ServiceResult.Ok("Rezervacija je otkazana, a termin je ponovo slobodan.");
        }

        public async Task<ServiceResult> DodajRecenzijuAsync(RecenzijaViewModel model, string korisnikId)
        {
            var rezervacija = await _context.Rezervacije
                .Include(r => r.Recenzija)
                .FirstOrDefaultAsync(r => r.Id == model.RezervacijaId && r.KorisnikId == korisnikId);

            if (rezervacija == null) return ServiceResult.Greska("Rezervacija nije pronađena.");
            if (rezervacija.Recenzija != null) return ServiceResult.Greska("Već ste ocenili ovaj termin.");

            var recenzija = new Recenzija
            {
                RezervacijaId = rezervacija.Id,
                KorisnikId = korisnikId,
                Ocena = model.Ocena,
                Komentar = model.Komentar,
                DatumObjave = DateTime.Now
            };

            _context.Recenzije.Add(recenzija);
            await _context.SaveChangesAsync();
            return ServiceResult.Ok("Hvala na oceni!");
        }

        public async Task<List<RecenzijaViewModel>> VratiRecenzijeZaSaluAsync(int salaId)
        {
            return await _context.Recenzije
                .Include(r => r.Korisnik)
                .Include(r => r.Rezervacija)
                    .ThenInclude(rez => rez.Termin)
                .Where(r => r.Rezervacija.Termin.SalaId == salaId)
                .OrderByDescending(r => r.DatumObjave)
                .Select(r => new RecenzijaViewModel
                {
                    Id = r.Id,
                    Ocena = r.Ocena,
                    Komentar = r.Komentar,
                    AutorImePrezime = $"{r.Korisnik.Ime} {r.Korisnik.Prezime}",
                    DatumObjave = r.DatumObjave
                })
                .ToListAsync();
        }
    }
}