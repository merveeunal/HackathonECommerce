using HackathonECommerce.Data;
using HackathonECommerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Text.Json; // JSON işlemleri için gerekli
using HackathonECommerce.Helpers;

namespace HackathonECommerce.Pages.Products
{
    public class DetailsModel : PageModel
    {
        private readonly HackathonECommerce.Data.ApplicationDbContext _context;
        private readonly IConfiguration _configuration; 

        
        public DetailsModel(HackathonECommerce.Data.ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration; 
        }

        [TempData]
        public string? YorumOzeti { get; set; }

        public Product Product { get; set; } = default!;
        public IList<Yorum> YorumListesi { get; set; } = default!;

        [BindProperty]
        public Yorum YeniYorum { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) { return NotFound(); }

            var product = await _context.Products.FirstOrDefaultAsync(m => m.Id == id);
            if (product == null) { return NotFound(); }

            Product = product;

            YorumListesi = await _context.Yorumlar
                                        .Where(y => y.UrunId == id)
                                        .OrderByDescending(y => y.OlusturmaTarihi)
                                        .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null) { return NotFound(); }

            if (!ModelState.IsValid)
            {
                await OnGetAsync(id);
                return Page();
            }

            YeniYorum.UrunId = id.Value;
            YeniYorum.OlusturmaTarihi = DateTime.Now;

            _context.Yorumlar.Add(YeniYorum);
            await _context.SaveChangesAsync();

            return RedirectToPage(new { id = id.Value });
        }

    
        public async Task<IActionResult> OnPostSummaryAsync(int id)
        {
            try
            {
                var yorumlar = await _context.Yorumlar.Where(y => y.UrunId == id).ToListAsync();

                if (yorumlar.Count == 0)
                {
                    YorumOzeti = "Özetlenecek yorum bulunamadı.";
                    return RedirectToPage(new { id = id });
                }

                var tumYorumlarMetni = string.Join("\n", yorumlar.Select(y => $"Puan: {y.Puan}/5, Yorum: {y.Icerik}"));
                string apiKey = _configuration["Gemini:ApiKey"];

                if (string.IsNullOrEmpty(apiKey))
                {
                    YorumOzeti = "API anahtarı bulunamadı.";
                    return RedirectToPage(new { id = id });
                }

                using (var httpClient = new HttpClient())
                {
                    var requestUri = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash-latest:generateContent?key={apiKey}";
                    var prompt = $"Aşağıdaki e-ticaret kullanıcı yorumlarını analiz et. Ürünün olumlu ve olumsuz yönlerini özetleyen kısa, bir paragraflık, Türkçe bir sonuç çıkar. Yorumlar şunlar:\n\n{tumYorumlarMetni}";
                    var content = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };
                    var response = await httpClient.PostAsJsonAsync(requestUri, content);

                    if (response.IsSuccessStatusCode)
                    {
                        var responseBody = await response.Content.ReadFromJsonAsync<JsonElement>();
                        YorumOzeti = responseBody.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString() ?? "Yapay zekadan boş veya geçersiz bir yanıt geldi.";
                    }
                    else
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        YorumOzeti = $"Yapay zekadan özet alınırken bir hata oluştu: {errorContent}";
                    }
                }
            }
            catch (Exception ex)
            {
                YorumOzeti = $"Beklenmedik bir hata oluştu: {ex.Message}";
            }

            return RedirectToPage(new { id = id });
        }

        public async Task<IActionResult> OnPostAddToCartAsync(int id)
        {
         
            List<SepetUrunu> sepet = SessionHelper.GetObjectFromJson<List<SepetUrunu>>(HttpContext.Session, "sepet") ?? new List<SepetUrunu>();

         
            var eklenecekUrun = await _context.Products.FindAsync(id);
            if (eklenecekUrun == null)
            {
                return NotFound(); 
            }

       
            var sepettekiUrun = sepet.FirstOrDefault(i => i.UrunId == id);

            if (sepettekiUrun != null)
            {
                
                sepettekiUrun.Miktar++;
            }
            else
            {
               
                sepet.Add(new SepetUrunu
                {
                    UrunId = eklenecekUrun.Id,
                    UrunAdi = eklenecekUrun.Name,
                    Miktar = 1,
                    Fiyat = eklenecekUrun.Price,
                    ResimAdresi = eklenecekUrun.ImageUrl
                });
            }

         
            SessionHelper.SetObjectAsJson(HttpContext.Session, "sepet", sepet);

           
            return RedirectToPage("/Index");
        }
    }
}