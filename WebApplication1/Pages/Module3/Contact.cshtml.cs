using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.IO;

namespace WebApplication1.Pages.Module3
{
    public class ContactModel : PageModel
    {
        [BindProperty]
        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [BindProperty]
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [BindProperty]
        [Required]
        [StringLength(1000, MinimumLength = 10)]
        public string Message { get; set; }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            string filePath = Path.Combine("App_Data", "contacts.txt");
            string data = $"{DateTime.Now}: Name: {FullName}, Email: {Email}, Message: {Message}";

            Directory.CreateDirectory("App_Data");
            System.IO.File.AppendAllText(filePath, data + Environment.NewLine);

            return RedirectToPage("ThankYou");
        }
    }
}
