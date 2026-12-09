using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportSala.DAL.Entities
{
    public class Sala
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Naziv { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string TipSporta { get; set; } = string.Empty; // npr. Mali fudbal, Košarka, Tenis

        public int KapacitetIgraca { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal CenaPoSatu { get; set; }

        [MaxLength(500)]
        public string? Opis { get; set; }

        [MaxLength(255)]
        public string? SlikaUrl { get; set; } // Ovde kasnije idu AI slike sala

        public ICollection<Termin> Termini { get; set; } = new List<Termin>();
    }
}