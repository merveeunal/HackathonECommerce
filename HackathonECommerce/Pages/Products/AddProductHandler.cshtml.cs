using HackathonECommerce.Data;
using HackathonECommerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HackathonECommerce.Pages.Products
{
    [IgnoreAntiforgeryToken] 
    public class AddProductHandlerModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public AddProductHandlerModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Product Product { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
              
                TempData["HataMesaji"] = "Form verileri geçersiz olduðu için ürün eklenemedi.";
                return RedirectToPage("./Index");
            }

            try
            {
                _context.Products.Add(Product);
                await _context.SaveChangesAsync();
                TempData["BasariMesaji"] = $"'{Product.Name}' ürünü baþarýyla eklendi.";
            }
            catch (Exception ex)
            {
                TempData["HataMesaji"] = $"VERÝTABANI HATASI: {ex.Message}";
            }

            return RedirectToPage("./Index");
        }
    }
}