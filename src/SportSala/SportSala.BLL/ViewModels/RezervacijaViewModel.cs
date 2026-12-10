using System.ComponentModel.DataAnnotations;

namespace SportSala.BLL.ViewModels
{
    public class KreirajRezervacijuViewModel
    {
        public int TerminId { get; set; }
        public string? SalaNaziv { get; set; }
        public string? TipSporta { get; set; }
        public DateTime DatumIVremePocetka { get; set; }
        public int TrajanjeUMinutima { get; set; }
        public decimal UkupnaCena { get; set; }
        public int MaksimalnoIgraca { get; set; }

        [Required(ErrorMessage = "Unesite broj igrača.")]
        [Range(1, 50, ErrorMessage = "Broj igrača mora biti najmanje 1.")]
        public int BrojIgraca { get; set; }

        [MaxLength(300)]
        public string? Napomena { get; set; }
    }

    public class RezervacijaPrikazViewModel
    {
        public int Id { get; set; }
        public int TerminId { get; set; }
        public string SalaNaziv { get; set; } = string.Empty;
        public string TipSporta { get; set; } = string.Empty;
        public DateTime DatumIVremePocetka { get; set; }
        public int TrajanjeUMinutima { get; set; }
        public int BrojIgraca { get; set; }
        public decimal UkupnaCena { get; set; }
        public string? Napomena { get; set; }
        public string KorisnikImePrezime { get; set; } = string.Empty;
        public string KorisnikEmail { get; set; } = string.Empty;
        public bool MozeOtkazati { get; set; }
        public bool ImaRecenziju { get; set; }
    }
}