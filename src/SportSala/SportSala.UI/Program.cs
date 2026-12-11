using SportSala.BLL;

var builder = WebApplication.CreateBuilder(args);

// Povezivanje sa BLL slojem (koji u sebi registruje bazu, Identity i servise)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' nije pronađen.");

builder.Services.AddBusinessLogicLayer(connectionString);

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Automatsko kreiranje baze, uloga, admin naloga i početnih sala pri pokretanju
await DbSeeder.SeedAsync(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // OBAVEZNO pre UseAuthorization!
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();