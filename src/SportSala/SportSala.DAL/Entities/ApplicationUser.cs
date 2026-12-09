using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace SportSala.DAL.Entities
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [MaxLength(50)]
        public string Ime { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Prezime { get; set; } = string.Empty;

        public ICollection<Rezervacija> Rezervacije { get; set; } = new List<Rezervacija>();
        public ICollection<Recenzija> Recenzije { get; set; } = new List<Recenzija>();
    }
}