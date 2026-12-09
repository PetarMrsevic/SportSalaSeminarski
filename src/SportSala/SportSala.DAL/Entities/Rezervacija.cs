using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportSala.DAL.Entities
{
    public class Rezervacija
    {
        public int Id { get; set; }

        public DateTime DatumRezervacije { get; set; } = DateTime.Now;

        public int BrojIgraca { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal UkupnaCena { get; set; }

        [MaxLength(300)]
        public string? Napomena { get; set; }

        // Veza ka Terminu
        public int TerminId { get; set; }
        public Termin Termin { get; set; } = null!;

        // Veza ka Korisniku
        [Required]
        public string KorisnikId { get; set; } = string.Empty;
        public ApplicationUser Korisnik { get; set; } = null!;

        // Veza ka Recenziji
        public Recenzija? Recenzija { get; set; }
    }
}