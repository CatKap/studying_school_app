using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;
using Microsoft.AspNetCore.Authorization;

[Authorize(Roles = "Teacher")]
public class TeachersController : Controller
{
    private readonly SchoolContext _context;
    public TeachersController(SchoolContext context) => _context = context;

    public async Task<IActionResult> AllGrades()
    {
        var grades = await _context.Grades
            .Include(g => g.Student)
            .Include(g => g.PlannedSubject)
            .ToListAsync();
        return View(grades);
    }

    public IActionResult AddGrade() => View();

    [HttpPost]
    public async Task<IActionResult> AddGrade(Grade grade)
    {
        _context.Grades.Add(grade);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(AllGrades));
    }
}
