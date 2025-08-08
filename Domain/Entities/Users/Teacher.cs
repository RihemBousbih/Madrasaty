namespace MadrasatyBackend.Domain.Entities.Users;

public class Teacher : Personnel
{
    public virtual ICollection<Examen> Exams   { get; set; } = null!;
    //public virtual ICollection<Course> Courses { get; set; } = null!;
    public virtual ICollection<Seance> Seances { get; set; } = null!;

    public virtual ICollection<Course> SupervisedCourses { get; set; } = new HashSet<Course>();
}