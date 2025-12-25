
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SchoolApp.Pages
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()
        {
            // Очищаем сессию
            HttpContext.Session.Clear();

            // Перенаправляем на главную
            return RedirectToPage("/Index");
        }
    }
}
