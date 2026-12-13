using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SportSala.DAL;
using SportSala.DAL.Entities;

namespace SportSala.BLL
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await context.Database.MigrateAsync();

            // 1. Kreiranje uloga
            string[] uloge = { "Admin", "Korisnik" };
            foreach (var uloga in uloge)
            {
                if (!await roleManager.RoleExistsAsync(uloga))
                {
                    await roleManager.CreateAsync(new IdentityRole(uloga));
                }
            }

            // 2. Kreiranje Admin naloga (Vlasnik sale)
            var adminEmail = "admin@sportsala.rs";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    Ime = "Vlasnik",
                    Prezime = "Sale",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(admin, "Admin123!");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            // 3. Kreiranje test Korisnika
            var userEmail = "marko@sportsala.rs";
            if (await userManager.FindByEmailAsync(userEmail) == null)
            {
                var korisnik = new ApplicationUser
                {
                    UserName = userEmail,
                    Email = userEmail,
                    Ime = "Marko",
                    Prezime = "Marković",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(korisnik, "Korisnik123!");
                await userManager.AddToRoleAsync(korisnik, "Korisnik");
            }

            // 4. Početne sale i termini
            if (!await context.Sale.AnyAsync())
            {
                var sala1 = new Sala
                {
                    Naziv = "Arena Balon Fudbal",
                    TipSporta = "Mali fudbal",
                    KapacitetIgraca = 12,
                    CenaPoSatu = 4000,
                    Opis = "Moderna veštačka trava poslednje generacije sa LED reflektorima i grejanim svlačionicama.",
                    SlikaUrl = "/images/fudbal.jpeg"
                };

                var sala2 = new Sala
                {
                    Naziv = "Hala Košarka Pro",
                    TipSporta = "Košarka",
                    KapacitetIgraca = 10,
                    CenaPoSatu = 3500,
                    Opis = "FIBA sertifikovani parket, profesionalni koševi i semafor.",
                    SlikaUrl = "/images/kosarka.jpeg"
                };

                var sala3 = new Sala
                {
                    Naziv = "Tenis Klub Central",
                    TipSporta = "Tenis",
                    KapacitetIgraca = 4,
                    CenaPoSatu = 2000,
                    Opis = "Zatvoreni teren sa brzom tvrdom podlogom za singl i dubl mečeve.",
                    SlikaUrl = "/images/tenis.jpeg"
                };

                context.Sale.AddRange(sala1, sala2, sala3);
                await context.SaveChangesAsync();

                var sutra = DateTime.Today.AddDays(1);
                context.Termini.AddRange(
                    new Termin { SalaId = sala1.Id, DatumIVremePocetka = sutra.AddHours(18), TrajanjeUMinutima = 60, Status = StatusTermina.Slobodan },
                    new Termin { SalaId = sala1.Id, DatumIVremePocetka = sutra.AddHours(20), TrajanjeUMinutima = 90, Status = StatusTermina.Slobodan },
                    new Termin { SalaId = sala2.Id, DatumIVremePocetka = sutra.AddHours(19), TrajanjeUMinutima = 60, Status = StatusTermina.Slobodan },
                    new Termin { SalaId = sala3.Id, DatumIVremePocetka = sutra.AddHours(17), TrajanjeUMinutima = 60, Status = StatusTermina.Slobodan }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}