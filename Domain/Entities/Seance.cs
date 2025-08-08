using MadrasatyBackend.Domain.Entities.Users;

namespace MadrasatyBackend.Domain.Entities;

public class Seance
{
    public int Id           { get; set; }
    public int ClassroomId  { get; set; }
    public int CourseId     { get; set; }
    public int TermId       { get; set; }
    public int? TeacherId   { get; set; }

    //public int Group       { get; set; }
    //public int RepeatEvery { get; set; } = 7;     // In Days: 1 (Monday)           5 (Friday)

    public string Title     { get; set; } = null!;  // ???
    public string? Remarques { get; set; }

    public DateTime StartDate { get; set; }         //             8:00              12:00
    public TimeSpan Duration  { get; set; }         //             1:30              2:00

    // public virtual string PresenceData { get; set; }  // [ {StudentId: 1, Presence = false} ]

    public virtual ICollection<Assiduite> Presences { get; set; } = new List<Assiduite>();
    public virtual ICollection<Recitation> Recitations { get; set; } = new List<Recitation>();

    public virtual Course    Course    { get; set; }
    public virtual Term      Term      { get; set; }
    public virtual Teacher?  Teacher   { get; set; }
    public virtual Classroom Classroom { get; set; }
}