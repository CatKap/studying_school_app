using SchoolApp.Models;
namespace SchoolApp.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string PasswordHash { get; set; }
    public string Role { get; set; }
    public int? GroupId { get; set; }
    public Group Group { get; set; }
    public ICollection<Grade> Grades { get; set; }
}
