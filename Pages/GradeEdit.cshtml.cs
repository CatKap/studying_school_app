using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Pages.Grades
{
    public class EditModel : PageModel
    {
        private readonly SchoolContext _context;

        public EditModel(SchoolContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Grade Grade { get; set; } = default!;

        public List<User> Students { get; set; } = new();
        public List<PlannedSubject> PlannedSubjects { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(role) || role != "Teacher")
                return RedirectToPage("/Index");

            Grade = await _context.Grades
                .Include(g => g.Student)
                .Include(g => g.PlannedSubject)
                    .ThenInclude(ps => ps.Subject)
                .Include(g => g.PlannedSubject.Group)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (Grade == null) return NotFound();

            Students = await _context.Users
                .Where(u => u.Role == "Student")
                .Include(u => u.Group)
                .ToListAsync();

            PlannedSubjects = await _context.PlannedSubjects
                .Include(ps => ps.Subject)
                .Include(ps => ps.Group)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var role = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(role) || role != "Teacher")
                return RedirectToPage("/Index");

            //if (!ModelState.IsValid) return Page();

            var gradeToUpdate = await _context.Grades.FindAsync(Grade.Id);

            if (gradeToUpdate == null) return NotFound();

            // Обновляем только необходимые поля
            gradeToUpdate.StudentId = Grade.StudentId;
            gradeToUpdate.PlannedSubjectId = Grade.PlannedSubjectId;
           gradeToUpdate.Score100 = Convert.ToInt32(Grade.Score100);
            //gradeToUpdate.Score100 = Grade.Score100;
            gradeToUpdate.Date = DateTime.UtcNow; // дата редактирования

            await _context.SaveChangesAsync();

            return RedirectToPage("/Index"); // возвращаем на главную
        }
    }
}
