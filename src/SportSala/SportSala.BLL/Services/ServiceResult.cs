namespace SportSala.BLL.Services
{
    public class ServiceResult
    {
        public bool Uspesno { get; set; }
        public string Poruka { get; set; } = string.Empty;

        public static ServiceResult Ok(string poruka = "") => new() { Uspesno = true, Poruka = poruka };
        public static ServiceResult Greska(string poruka) => new() { Uspesno = false, Poruka = poruka };
    }
}