using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class CytatyModel : PageModel
    {
        public static readonly string[] Quotes =

{

    "Секрет успіху — це почати.",

    "Вчитися ніколи не пізно.",

    "Кожна помилка — це крок до перемоги.",

    "Сьогодні — найкращий день, щоб почати.",

    "Мрій масштабно, працюй наполегливо."

};
        public string RandomCytata { get; set; }
        public void OnGet()
        {
            int index = new Random().Next(Quotes.Length);
            RandomCytata = Quotes[index];
        }
    }
}
