using HackathonECommerce.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HackathonECommerce.Pages
{
    public class OdemeModel : PageModel
    {
        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
           
            HttpContext.Session.Remove("sepet");

         
            return RedirectToPage("/SiparisOnay");
        }
    }
}