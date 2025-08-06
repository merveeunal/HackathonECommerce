using HackathonECommerce.Data;
using HackathonECommerce.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HackathonECommerce.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Product> Product { get; set; } = new List<Product>();

        public async Task OnGetAsync()
        {
            Product = await _context.Products.OrderBy(p => p.Name).ToListAsync();
        }
    }
}