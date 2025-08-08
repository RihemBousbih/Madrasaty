using MadrasatyBackend.Domain.Entities.Users;

namespace MadrasatyBackend.Domain.Entities;

public class Term : TimePeriod
{
    public int SchoolId   { get; set; }
    public int Recurrence { get; set; }       // Number of days (365 → Term = 1 year, 180 → Term = Semester, ...)

    public virtual ICollection<Course>  Courses  { get; set; }
    public virtual ICollection<Member> Students { get; set; }
    public virtual ICollection<Seance>  Seances  { get; set; }
    public virtual ICollection<Examen>  Exams    { get; set; }

    public virtual School School { get; set; }
}