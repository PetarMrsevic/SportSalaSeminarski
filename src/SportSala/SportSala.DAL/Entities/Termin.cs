using System.ComponentModel.DataAnnotations;

namespace SportSala.DAL.Entities
{
    public enum StatusTermina
    {
        Slobodan = 0,
        Zauzet = 1,
        Otkazan = 2
    }

    public class Termin
    {
        public int Id { get; set; }

        [Required]
        public DateTime DatumIVremePocetka { get; set; }

        public int TrajanjeUMinutima { get; set; } = 60;

        public StatusTermina Status { get; set; } = StatusTermina.Slobodan;

        // Veza ka Sali
        public int SalaId { get; set; }
        public Sala Sala { get; set; } = null!;

        // Veza ka Rezervaciji (kada korisnik zakaze)
        public Rezervacija? Rezervacija { get; set; }
    }
}