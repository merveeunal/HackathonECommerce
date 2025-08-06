using HackathonECommerce.Helpers;
using HackathonECommerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HackathonECommerce.Pages
{
    public class SepetModel : PageModel
    {
        public List<SepetUrunu> Sepet { get; set; } = new List<SepetUrunu>();
        public decimal ToplamTutar { get; set; }

        public void OnGet()
        {
        
            Sepet = SessionHelper.GetObjectFromJson<List<SepetUrunu>>(HttpContext.Session, "sepet") ?? new List<SepetUrunu>();
    
            ToplamTutar = Sepet.Sum(urun => urun.Toplam);
        }

        public IActionResult OnPostRemove(int id)
        {
         
            Sepet = SessionHelper.GetObjectFromJson<List<SepetUrunu>>(HttpContext.Session, "sepet") ?? new List<SepetUrunu>();

        
            var kaldirilacakUrun = Sepet.FirstOrDefault(u => u.UrunId == id);
            if (kaldirilacakUrun != null)
            {
              
                Sepet.Remove(kaldirilacakUrun);
               
                SessionHelper.SetObjectAsJson(HttpContext.Session, "sepet", Sepet);
            }

          
            return RedirectToPage();
        }
    }
}