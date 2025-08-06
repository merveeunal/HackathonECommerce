namespace HackathonECommerce.Models
{
    public class SepetUrunu
    {
        public int UrunId { get; set; }
        public string UrunAdi { get; set; }
        public int Miktar { get; set; }
        public decimal Fiyat { get; set; }
        public string ResimAdresi { get; set; }

        public decimal Toplam => Miktar * Fiyat;
    }
}