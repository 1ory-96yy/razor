using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class DataModel : PageModel
    {
        
        public void OnGet()
        {
            ViewData["Message"] = "Hi from the other side";
        }
    }
}
