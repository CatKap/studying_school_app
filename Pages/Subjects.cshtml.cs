using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Pages.Subjects
{
    public class IndexModel : PageModel
    {
        private readonly SchoolContext _context;

        public IndexModel(SchoolContext context)
        {
            _context = context;
        }

        public List<Subject> Subjects { get; set; } = new();
        public List<Group> Groups { get; set; } = new();

        [BindProperty]
        public string NewSubjectName { get; set; } = "";

        [BindProperty]
        public int EditSubjectId { get; set; }
        [BindProperty]
        public string EditSubjectName { get; set; } = "";

        public async Task<IActionResult> OnGetAsync()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Teacher")
                return RedirectToPage("/Index");

            Subjects = await _context.Subjects.ToListAsync();
            Groups = await _context.Groups.ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Teacher") return RedirectToPage("/Index");

            if (!string.IsNullOrWhiteSpace(NewSubjectName))
            {
                var subject = new Subject
                {
                    Name = NewSubjectName,
                    LastControlDate = DateTime.UtcNow
                };

                _context.Subjects.Add(subject);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEdit(int id)
        {
            Subjects = await _context.Subjects.ToListAsync();
            Groups = await _context.Groups.ToListAsync();
            EditSubjectId = id;

            var subject = _context.Subjects.Find(id);
            if (subject != null)
            {
                EditSubjectName = subject.Name;
            } else {
              return RedirectToPage("/Error");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostSaveEditAsync(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Teacher") return RedirectToPage("/Index");

            var subject = await _context.Subjects.FindAsync(id);
            if (subject != null)
            {
                subject.Name = EditSubjectName;

                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public IActionResult OnPostCancelEdit()
        {
            EditSubjectId = 0;
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Teacher") return RedirectToPage("/Index");

            var subject = await _context.Subjects.FindAsync(id);
            if (subject != null)
            {
                _context.Subjects.Remove(subject);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}
