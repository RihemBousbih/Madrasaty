using MadrasatyBackend.Domain.Entities.Users;

namespace MadrasatyBackend.Domain.Entities;

public class Examen : TimePeriod
{
    public int TermId         { get; set; }
    public int CourseId       { get; set; }
    public int TeacherId   { get; set; }

    public bool   IsDeleted   { get; set; }
    public double Coefficient { get; set; }

    public virtual ICollection<Student>    Students { get; set; }
    public virtual ICollection<ExamenNote> Notes    { get; set; } = new List<ExamenNote>();

    public virtual Term    Term       { get; set; }
    public virtual Course  Course     { get; set; }
    public virtual Teacher Teacher { get; set; }
}