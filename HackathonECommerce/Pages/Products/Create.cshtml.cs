using HackathonECommerce.Data;
using HackathonECommerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace HackathonECommerce.Pages.Products
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public CreateModel(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Product Product { get; set; } = default!;

     
        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
               
                _context.Products.Add(Product);
                await _context.SaveChangesAsync();

               
                TempData["BasariMesaji"] = $"'{Product.Name}' adlı ürün başarıyla oluşturuldu!";
            }
            catch (Exception ex)
            {
               
                TempData["HataMesaji"] = $"ÜRÜN OLUŞTURMA HATASI: {ex.Message} --- İÇ HATA (Inner Exception): {ex.InnerException?.Message}";
            }

           
            return RedirectToPage("./Index");
        }

        
        public async Task<IActionResult> OnPostGenerateDescriptionAsync()
        {
            ModelState.Remove("Product.Description");
            ModelState.Remove("Product.Price");
            ModelState.Remove("Product.ImageUrl");

            if (string.IsNullOrEmpty(Product.Name))
            {
                ModelState.AddModelError("Product.Name", "Lütfen önce bir ürün adı girin.");
                return Page();
            }

            try
            {
                string apiKey = _configuration["Gemini:ApiKey"];
                if (string.IsNullOrEmpty(apiKey))
                {
                    Product.Description = "API anahtarı 'secrets.json' dosyasında bulunamadı.";
                    return Page();
                }

                using (var httpClient = new HttpClient())
                {
                    var requestUri = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash-latest:generateContent?key={apiKey}";
                    var prompt = $"'{Product.Name}' adlı bir e-ticaret ürünü için 2 cümlelik, ilgi çekici ve Türkçe bir ürün açıklaması yaz.";

                    var content = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };
                    var response = await httpClient.PostAsJsonAsync(requestUri, content);

                    if (response.IsSuccessStatusCode)
                    {
                        var responseBody = await response.Content.ReadFromJsonAsync<JsonElement>();
                        Product.Description = responseBody.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString() ?? "Açıklama alınamadı.";
                    }
                    else
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        Product.Description = $"API Hatası ({response.StatusCode}): {errorContent}";
                    }
                }
            }
            catch (Exception ex)
            {
                Product.Description = $"Beklenmedik bir hata oluştu: {ex.Message}";
            }

            return Page();
        }
    }
}