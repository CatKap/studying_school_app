using SchoolApp.Models;
namespace SchoolApp.Models;
public class PlannedSubject
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public Subject Subject { get; set; }

    public int GroupId { get; set; }
    public Group Group { get; set; }

   public DateTime LastControlDate { get; set; } // дата контрольного
    public ICollection<Grade> Grades { get; set; } // реальные оценки студентов
}
