using System.ComponentModel.DataAnnotations;

namespace SportSala.DAL.Entities
{
    public class Recenzija
    {
        public int Id { get; set; }

        [Range(1, 5)]
        public int Ocena { get; set; }

        [MaxLength(500)]
        public string? Komentar { get; set; }

        public DateTime DatumObjave { get; set; } = DateTime.Now;

        // Veza ka Rezervaciji
        public int RezervacijaId { get; set; }
        public Rezervacija Rezervacija { get; set; } = null!;

        // Veza ka Korisniku
        [Required]
        public string KorisnikId { get; set; } = string.Empty;
        public ApplicationUser Korisnik { get; set; } = null!;
    }
}