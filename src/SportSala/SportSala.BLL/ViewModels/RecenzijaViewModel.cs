using System.ComponentModel.DataAnnotations;

namespace SportSala.BLL.ViewModels
{
    public class RecenzijaViewModel
    {
        public int Id { get; set; }
        public int RezervacijaId { get; set; }
        public string? SalaNaziv { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Ocena mora biti između 1 i 5.")]
        public int Ocena { get; set; } = 5;

        [MaxLength(500)]
        public string? Komentar { get; set; }

        public string? AutorImePrezime { get; set; }
        public DateTime DatumObjave { get; set; }
    }
}