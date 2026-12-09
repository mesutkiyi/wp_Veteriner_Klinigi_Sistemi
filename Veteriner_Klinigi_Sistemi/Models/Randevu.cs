namespace Veteriner_Klinigi_Sistemi.Models
{
    public class Randevu
    {
        public int Id { get; set; }
        public int HayvanId { get; set; }
        public int VeterinerHekimId { get; set; }
        public int HizmetId { get; set; }
        public DateTime Tarih { get; set; }
        public string Saat { get; set; }
        public string Durum { get; set; }
    }
}
