using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class TempModel : PageModel
    {
        [BindProperty]
        public int Celsij { get; set; }
        public int? Farengejt { get; set; }
        public void OnPost()
        {
            Farengejt = Celsij * 9 / 5 + 32;

        }

    }
}
