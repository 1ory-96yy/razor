using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.IO;

namespace WebApplication1.Pages.Module3
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [BindProperty]
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [BindProperty]
        [Required]
        [StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [BindProperty]
        [Required]
        [Compare("Password")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

        [BindProperty]
        [Range(18, 100)]
        public int Age { get; set; }

        [TempData]
        public string SuccessMessage { get; set; }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            string filePath = Path.Combine("App_Data", "registrations.txt");
            string data = $"{DateTime.Now}: Name: {Name}, Email: {Email}, Age: {Age}";

            Directory.CreateDirectory("App_Data");
            System.IO.File.AppendAllText(filePath, data + Environment.NewLine);

            SuccessMessage = "Реєстрація успішна!";
            return RedirectToPage("Success");
        }
    }
}
