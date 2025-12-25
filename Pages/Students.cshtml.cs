using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Pages.Students
{
    public class IndexModel : PageModel
    {
        private readonly SchoolContext _context;

        public IndexModel(SchoolContext context)
        {
            _context = context;
        }

        public List<StudentViewModel> Students { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Teacher")
                return RedirectToPage("/Index");

            Students = await _context.Users
                .Where(u => u.Role == "Student")
                .Include(u => u.Group)
                .Select(u => new StudentViewModel
                {
                    Id = u.Id,
                    Username = u.Username,
                    GroupName = u.Group != null ? u.Group.Name : ""
                })
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var student = await _context.Users.FindAsync(id);
            if (student == null)
                return NotFound();

            _context.Users.Remove(student);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }

    public class StudentViewModel
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string FullName { get; set; } = "";
        public string GroupName { get; set; } = "";
    }
}
