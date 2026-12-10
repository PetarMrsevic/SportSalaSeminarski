using System.ComponentModel.DataAnnotations;

namespace SportSala.BLL.ViewModels
{
    public class TerminViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Izaberite salu.")]
        public int SalaId { get; set; }

        public string? SalaNaziv { get; set; }
        public string? TipSporta { get; set; }
        public string? SalaSlikaUrl { get; set; }
        public int KapacitetIgraca { get; set; }

        [Required(ErrorMessage = "Datum i vreme početka su obavezni.")]
        public DateTime DatumIVremePocetka { get; set; } = DateTime.Now.AddDays(1).Date.AddHours(18);

        [Range(30, 240, ErrorMessage = "Trajanje mora biti između 30 i 240 minuta.")]
        public int TrajanjeUMinutima { get; set; } = 60;

        public string Status { get; set; } = "Slobodan";

        // Automatski obračunata cena u BLL-u
        public decimal IzracunataCena { get; set; }
    }
}