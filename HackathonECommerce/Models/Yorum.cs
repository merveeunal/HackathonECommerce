using System.ComponentModel.DataAnnotations; 

namespace HackathonECommerce.Models
{
    public class Yorum
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Yorum içeriği boş olamaz.")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Yorum en az 10, en fazla 500 karakter olmalıdır.")]
        public string Icerik { get; set; } 

        [Range(1, 5, ErrorMessage = "Lütfen 1 ile 5 arasında bir puan verin.")]
        public int Puan { get; set; } 

        public DateTime OlusturmaTarihi { get; set; }

        public int UrunId { get; set; }
        public Product? Urun { get; set; }
    }
}
