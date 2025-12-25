using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Models;
using SchoolApp.Data;
using Microsoft.AspNetCore.Authorization;

[Authorize(Roles = "Student")]
public class StudentsController : Controller
{
    private readonly SchoolContext _context;
    public StudentsController(SchoolContext context) => _context = context;

    public async Task<IActionResult> MyGrades()
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
        var grades = await _context.Grades
            .Where(g => g.StudentId == userId)
            .Include(g => g.PlannedSubject)
            .ToListAsync();
        return View(grades);
    }
}

