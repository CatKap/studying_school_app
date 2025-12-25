using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;
using System.Security.Cryptography;
using System.Text;

namespace SchoolApp.Pages
{
    public class LoginModel : PageModel
    {
        private readonly SchoolContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LoginModel(SchoolContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ErrorMessage { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Введите логин")]
            [Display(Name = "Логин")]
            public string Username { get; set; }

            [Required(ErrorMessage = "Введите пароль")]
            [DataType(DataType.Password)]
            [Display(Name = "Пароль")]
            public string Password { get; set; }

            [Display(Name = "Запомнить меня")]
            public bool RememberMe { get; set; }
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            // Находим пользователя
            var user = await _context.Users
                .Include(u => u.Group)
                .FirstOrDefaultAsync(u => u.Username == Input.Username);

            if (user == null || !VerifyPassword(Input.Password, user.PasswordHash))
            {
                ErrorMessage = "Неверный логин или пароль";
                return Page();
            }

            // Создаем сессию
            var sessionId = Guid.NewGuid().ToString();
            _httpContextAccessor.HttpContext.Session.SetString("UserId", user.Id.ToString());
            _httpContextAccessor.HttpContext.Session.SetString("Username", user.Username);
            _httpContextAccessor.HttpContext.Session.SetString("Role", user.Role);
            _httpContextAccessor.HttpContext.Session.SetString("SessionId", sessionId);

            if (user.GroupId.HasValue)
            {
                _httpContextAccessor.HttpContext.Session.SetString("GroupId", user.GroupId.Value.ToString());
            }

            // Устанавливаем куки
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true, // Используйте true в production с HTTPS
                SameSite = SameSiteMode.Strict,
                IsEssential = true
            };

            if (Input.RememberMe)
            {
                cookieOptions.Expires = DateTimeOffset.Now.AddDays(30);
            }

            Response.Cookies.Append("AuthSession", sessionId, cookieOptions);

            // Перенаправляем на главную страницу
            return RedirectToPage("/Index");
        }

        private bool VerifyPassword(string password, string storedHash)
        {
            // Вам нужно реализовать проверку пароля
            // Если вы используете BCrypt, то:
            // return BCrypt.Net.BCrypt.Verify(password, storedHash);
            
            // Простая реализация для примера (НЕ используйте в production!)
            // В реальном приложении используйте хеширование с солью
            using var sha256 = SHA256.Create();
            var hashedPassword = Convert.ToBase64String(
                sha256.ComputeHash(Encoding.UTF8.GetBytes(password)));
            return hashedPassword == storedHash;
        }
    }
}
