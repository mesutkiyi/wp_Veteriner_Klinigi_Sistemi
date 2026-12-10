namespace Veteriner_Klinigi_Sistemi.Models
{
    public class AsiKaydi
    {
        public int Id { get; set; }
        public int HayvanId { get; set; }
        public string AsiAdi { get; set; } = string.Empty;
        public DateTime AsiTarihi { get; set; }
        public DateTime? SonrakiAsiTarihi { get; set; }
    }
}
