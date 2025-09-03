using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class ContactModel : PageModel
    {
        [BindProperty]
        public string Name { get; set; }
        public string HiName { get; set; }
        public void OnGet()
        {
        }
        public void OnPost()
        {
            HiName = "Hi " + Name;
        }
    }
}
