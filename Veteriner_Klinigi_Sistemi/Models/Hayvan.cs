using Microsoft.AspNetCore.Identity;

namespace Veteriner_Klinigi_Sistemi.Models
{
    public class Hayvan
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Tur { get; set; }
        public string Cins { get; set; }
        public string HayvanSahibiID { get; set; } = string.Empty;
        public IdentityUser? HayvanSahibi { get; set; }

    }
}
