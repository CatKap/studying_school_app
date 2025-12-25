namespace SchoolApp.Models;

public class Group
{
    public int Id { get; set; }
    public string Name { get; set; }
    public ICollection<User> Users { get; set; }
    public ICollection<Subject> Subjects { get; set; }
}
