using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class HelloModel : PageModel
    {
        public string Mess { get; set; } 
        public void OnGet()
        {
            Mess = "Hello students!";
        }
    }
}
