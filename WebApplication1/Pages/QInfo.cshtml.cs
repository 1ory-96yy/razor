using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class QInfoModel : PageModel
    {
        public int Id { get; set; }
        public string Color { get; set; }
        public int Num { get; set; }
        public void OnGet(int id, string color, int num)
        {
            Id = id;
            Color = color;
            Num = num;
        }
    }
}
