using SchoolApp.Models;
namespace SchoolApp.Models;

public class Subject
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime LastControlDate { get; set; }
    public ICollection<Grade> Grades { get; set; }
}
