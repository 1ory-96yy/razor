using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class ComentModel : PageModel
    {
        [BindProperty]
        public string Coment { get; set; }
        public void OnGet()
        {

        }
        public void OnPost()
        {
            ViewData["com"] = Coment;
        }
    }
}
