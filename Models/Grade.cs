using SchoolApp.Models;
namespace SchoolApp.Models;

public class Grade
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public User Student { get; set; }

    public int PlannedSubjectId { get; set; }
    public PlannedSubject PlannedSubject { get; set; }

    public int Score100 { get; set; }
    public DateTime Date { get; set; }

    public int Score5 => (int)Math.Round(Score100 / 20.0);
}
