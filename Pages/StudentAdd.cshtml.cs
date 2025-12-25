using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;
using System.Security.Cryptography;
using System.Text;

namespace SchoolApp.Pages.Students
{
    public class AddModel : PageModel
    {
        private readonly SchoolContext _context;

        public AddModel(SchoolContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Username { get; set; } = "";


        [BindProperty]
        public string Password { get; set; } = "";

        [BindProperty]
        public int GroupId { get; set; }

        public List<SelectListItem> GroupOptions { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Teacher")
                return RedirectToPage("/Index");

            GroupOptions = await _context.Groups
                .Select(g => new SelectListItem { Value = g.Id.ToString(), Text = g.Name })
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            // Хешируем пароль перед сохранением
            var passwordHash = ComputeSha256Hash(Password);

            var student = new User
            {
                Username = Username,
                Role = "Student",
                GroupId = GroupId,
                PasswordHash = passwordHash
            };

            _context.Users.Add(student);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Students");
        }

        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                var builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                    builder.Append(bytes[i].ToString("x2"));
                return builder.ToString();
            }
        }
    }
}
