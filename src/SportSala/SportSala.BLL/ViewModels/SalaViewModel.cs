using System.ComponentModel.DataAnnotations;

namespace SportSala.BLL.ViewModels
{
    public class SalaViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Naziv sale je obavezan.")]
        [MaxLength(100)]
        public string Naziv { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tip sporta je obavezan.")]
        [MaxLength(50)]
        public string TipSporta { get; set; } = string.Empty;

        [Range(2, 50, ErrorMessage = "Kapacitet mora biti između 2 i 50 igrača.")]
        public int KapacitetIgraca { get; set; }

        [Range(100, 100000, ErrorMessage = "Cena po satu mora biti veća od 100 RSD.")]
        public decimal CenaPoSatu { get; set; }

        [MaxLength(500)]
        public string? Opis { get; set; }

        public string? SlikaUrl { get; set; }

        // Izračunata vrednost iz BLL-a
        public double ProsecnaOcena { get; set; }
        public int BrojSlobodnihTermina { get; set; }
    }
}