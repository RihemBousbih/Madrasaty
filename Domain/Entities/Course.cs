using MadrasatyBackend.Domain.Entities.Users;

namespace MadrasatyBackend.Domain.Entities;

public class Course : BaseEntity
{
    public int? TeacherId { get; set; }
    public int  DisciplineId  { get; set; }

    public string Name        { get; set; } = null!;    // Physics
    public int    Level       { get; set; }             // 1 = 1e année, 2 = 2e année, ...
    public int    Coefficient { get; set; }
    public bool   Active      { get; set; } = true;     // false = Archived course

    public virtual ICollection<Student> Students { get; set; }
    public virtual ICollection<Term>    Terms    { get; set; }      // = Period (Trimester, Semester, ...)
    public virtual ICollection<Seance>  Seances  { get; set; }
    //public virtual ICollection<Course> RequiredCourses { get; set; }

    public virtual Teacher?   Supervisor { get; set; }              // = Chargé de cours = Course Leader
    public virtual Discipline Discipline { get; set; } = null!;     // = Department (i.e. Engineering)
    public virtual ICollection<Examen> Exams { get; set; }
    public virtual ICollection<Presence> Presences { get; set; }



}