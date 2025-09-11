using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.IO;

namespace WebApplication1.Pages.Module3
{
    public class NewsletterModel : PageModel
    {
        [BindProperty]
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [TempData]
        public string SuccessMessage { get; set; }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            string filePath = Path.Combine("App_Data", "newsletter.txt");
            string data = $"{DateTime.Now}: {Email}";

            Directory.CreateDirectory("App_Data");
            System.IO.File.AppendAllText(filePath, data + Environment.NewLine); 

            SuccessMessage = "Ви успішно підписалися на новини!";
            return RedirectToPage("Success");
        }
    }
}
