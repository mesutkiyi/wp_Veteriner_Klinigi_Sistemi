namespace Veteriner_Klinigi_Sistemi.Models
{
    public class VeterinerHekim
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string UzmanlikAlani { get; set; }
        public string UserId { get; set; }
        public object User { get; internal set; }
    }
}
