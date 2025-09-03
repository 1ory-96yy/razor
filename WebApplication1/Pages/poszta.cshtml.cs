using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class posztaModel : PageModel
    {
        [BindProperty]
        public string Name { get; set; }
        public void OnGet()
        {
            
        }
        public void OnPost()
        {
            Name = Name;
        }
    }
}
