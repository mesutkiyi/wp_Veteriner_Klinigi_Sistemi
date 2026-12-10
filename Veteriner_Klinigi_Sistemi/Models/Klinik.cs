namespace Veteriner_Klinigi_Sistemi.Models
{
    public class Klinik
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Adres { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public TimeSpan MesaiSaatiBaslangic { get; set; }
        public TimeSpan MesaiSaatiBitis { get; set; }
    }
}
