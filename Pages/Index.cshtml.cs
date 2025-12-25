using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly SchoolContext _context;

        public IndexModel(SchoolContext context)
        {
            _context = context;
        }

        // Оценки для таблиц
        public List<GradeViewModel> StudentGrades { get; set; } = new();
        public List<GradeViewModel> AllGrades { get; set; } = new();

        // Для формы добавления
        public List<PlannedSubject> PlannedSubjects { get; set; } = new();
        public List<User> Students { get; set; } = new();

        [BindProperty]
        public int NewGradeStudentId { get; set; }

        [BindProperty]
        public int NewGradePlannedSubjectId { get; set; }

        [BindProperty]
        public int NewGradeScore100 { get; set; }

        public async Task OnGetAsync()
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (username == null) return;

            if (role == "Student")
            {
                StudentGrades = await _context.Grades
                    .Include(g => g.Student)
                    .Include(g => g.PlannedSubject)
                        .ThenInclude(ps => ps.Subject)
                    .Where(g => g.Student.Username == username)
                    .Select(g => new GradeViewModel
                    {
                        Id = g.Id,
                        SubjectName = g.PlannedSubject.Subject.Name,
                        Score100 = g.Score100,
                        Score5 = g.Score5,
                        Date = g.Date,
                        SubjectLastControl = g.PlannedSubject.LastControlDate
                    }).ToListAsync();
            }
            else if (role == "Teacher")
            {
                AllGrades = await _context.Grades
                    .Include(g => g.Student)
                    .Include(g => g.PlannedSubject)
                        .ThenInclude(ps => ps.Subject)
                    .Select(g => new GradeViewModel
                    {
                        Id = g.Id,
                        StudentName = g.Student.Username,
                        SubjectName = g.PlannedSubject.Subject.Name,
                        Score100 = g.Score100,
                        Score5 = g.Score5,
                        Date = g.Date,
                        SubjectLastControl = g.PlannedSubject.LastControlDate
                    }).ToListAsync();

                PlannedSubjects = await _context.PlannedSubjects
                    .Include(ps => ps.Subject)
                    .Include(ps => ps.Group)
                    .ToListAsync();

                Students = await _context.Users
                    .Where(u => u.Role == "Student")
                    .Include(u => u.Group)
                    .ToListAsync();
            }
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Teacher") return RedirectToPage("/Index");

            if (NewGradeStudentId == 0 || NewGradePlannedSubjectId == 0) return Page();

            if(NewGradeScore100 > 100 || NewGradeScore100 < 0){
              return RedirectToPage("/Index");
            }

            var grade = new Grade
            {
                StudentId = NewGradeStudentId,
                PlannedSubjectId = NewGradePlannedSubjectId,
                Score100 = NewGradeScore100,
                Date = DateTime.UtcNow // UTC
                // Score5 вычисляется автоматически
            };

            _context.Grades.Add(grade);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var grade = await _context.Grades.FindAsync(id);
            if (grade == null) return NotFound();

            _context.Grades.Remove(grade);
            await _context.SaveChangesAsync();
            return RedirectToPage();
        }
    }

    public class GradeViewModel
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = "";
        public string SubjectName { get; set; } = "";
        public int Score100 { get; set; }
        public int Score5 { get; set; } // НЕ вводится пользователем
        public DateTime Date { get; set; }
        public DateTime SubjectLastControl { get; set; }
    }
}
