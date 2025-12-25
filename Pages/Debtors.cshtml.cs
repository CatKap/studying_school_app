using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Pages
{
    public class DebtorsModel : PageModel
    {
        private readonly SchoolContext _context;

        public DebtorsModel(SchoolContext context)
        {
            _context = context;
        }

        public List<DebtorViewModel> Debtors { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Teacher")
            {
                // Только учителя могут видеть страницу
                return RedirectToPage("/Index");
            }

            // Получаем все плановые предметы с группой
            var plannedSubjects = await _context.PlannedSubjects
                .Include(ps => ps.Subject)
                .Include(ps => ps.Group)
                .ToListAsync();

            // Получаем всех студентов
            var students = await _context.Users
                .Where(u => u.Role == "Student")
                .Include(u => u.Grades)
                .ToListAsync();

            var debtors = new List<DebtorViewModel>();

            foreach (var student in students)
            {
                // Получаем все плановые предметы этой группы
                var subjectsForStudent = plannedSubjects
                    .Where(ps => ps.GroupId == student.GroupId && ps.LastControlDate < DateTime.Now);

                foreach (var ps in subjectsForStudent)
                {
                    // Ищем оценку студента по этому предмету
                    var grade = student.Grades
                        .FirstOrDefault(g => g.PlannedSubjectId == ps.Id);

                    if (grade == null)
                    {
                        debtors.Add(new DebtorViewModel
                        {
                            StudentName = student.Username,
                            SubjectName = ps.Subject.Name,
                            Score100 = grade?.Score100 ?? 0,
                            Score5 = grade?.Score5 ?? 0,
                            Date = grade?.Date ?? DateTime.MinValue,
                            SubjectLastControl = ps.LastControlDate
                        });
                    }
                }
            }

            Debtors = debtors.OrderBy(d => d.StudentName).ThenBy(d => d.SubjectName).ToList();

            return Page();
        }
    }

    public class DebtorViewModel
    {
        public string StudentName { get; set; } = "";
        public string SubjectName { get; set; } = "";
        public int Score100 { get; set; }
        public int Score5 { get; set; }
        public DateTime Date { get; set; }
        public DateTime SubjectLastControl { get; set; }
    }
}
