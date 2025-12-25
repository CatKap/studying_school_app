using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Pages
{
    public class PlannedModel : PageModel
    {
        private readonly SchoolContext _context;

        public PlannedModel(SchoolContext context)
        {
            _context = context;
        }

        [BindProperty]
        public int SelectedGroupId { get; set; }

        [BindProperty]
        public int SelectedSubjectId { get; set; }

        [BindProperty]
        public DateTime NewControlDate { get; set; } = DateTime.UtcNow;

        public List<Group> Groups { get; set; } = new();
        public List<Subject> Subjects { get; set; } = new();
        public List<PlannedSubject> PlannedSubjects { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
          var username = HttpContext.Session.GetString("Username");
          var role = HttpContext.Session.GetString("Role");

          if (username == null)
            return RedirectToPage("/Index");

          if (role != "Teacher")
            return RedirectToPage("/Index");

            Groups = await _context.Groups.ToListAsync();
            Subjects = await _context.Subjects.ToListAsync();
            PlannedSubjects = await _context.PlannedSubjects
                .Include(p => p.Group)
                .Include(p => p.Subject)
                .ToListAsync();
            return Page();
        }

public async Task<IActionResult> OnPostAddAsync()
{
      var username = HttpContext.Session.GetString("Username");
      var role = HttpContext.Session.GetString("Role");

      if (username == null)
        return RedirectToPage("/Index");

      if (role != "Teacher")
        return RedirectToPage("/Index");

    if (SelectedGroupId == 0 || SelectedSubjectId == 0)
    {
        ModelState.AddModelError("", "Выберите группу и предмет.");
        await OnGetAsync();
        return Page();
    }

    var planned = new PlannedSubject
    {
        GroupId = SelectedGroupId,
        SubjectId = SelectedSubjectId,
        // Преобразуем в UTC
        LastControlDate = DateTime.SpecifyKind(NewControlDate, DateTimeKind.Utc)
    };

    _context.PlannedSubjects.Add(planned);
    await _context.SaveChangesAsync();

    return RedirectToPage(); // Перезагружаем страницу
}

    }
}
