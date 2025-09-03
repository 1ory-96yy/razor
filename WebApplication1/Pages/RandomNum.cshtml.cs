using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class RandomNumModel : PageModel
    {
        public int RandomNumber { get; set; }
        public void OnGet()
        {
            RandomNumber =new Random().Next(1, 101);
        }
    }
}
