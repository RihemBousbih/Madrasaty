namespace MadrasatyBackend.Domain.Entities.Users;

public class Student : Member
{
    public UserType UserType { get; set; } = UserType.Student;
    public virtual ICollection<Course>     Courses     { get; set; }
    public virtual ICollection<Examen>     Examens       { get; set; }
    public virtual ICollection<ExamenNote> Notes       { get; set; }
    public virtual ICollection<Recitation> Recitations { get; set; }
    public virtual ICollection<Assiduite>  Presences   { get; set; }
    public virtual ICollection<Presence> Presencess { get; set; }


    //public virtual Parent Parent { get; set; } =  null!;
}