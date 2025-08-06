using HackathonECommerce.Data;
using HackathonECommerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HackathonECommerce.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Product> ProductList { get; set; } = new List<Product>();

        [BindProperty(SupportsGet = true)]
        public string? AramaTerimi { get; set; }

        public async Task OnGetAsync()
        {
            var urunler = from u in _context.Products
                          select u;

            if (!string.IsNullOrEmpty(AramaTerimi))
            {
                urunler = urunler.Where(u => u.Name.Contains(AramaTerimi));
            }

            ProductList = await urunler.OrderBy(u => u.Name).ToListAsync();
        }
    }
}