using MadrasatyBackend.Domain.Entities.Users;

namespace MadrasatyBackend.Domain.Entities;

public class Recitation : BaseEntity
{
    public int StudentId { get; set; }
    public int SeanceId   { get; set; }

    public int VerseStart { get; set; }
    public int VerseEnd   { get; set; }
    public int Rating     { get; set; }
    public string   Remarques { get; set; } = null!;
    public DateTime Date      { get; set; }

    public string Errors  { get; set; }  // [ { Title: "...", ErrorCode: "..." } ]
    // public virtual ICollection<RecitationError> Errors { get; set; }

    public virtual Member? Student { get; set; }
    public virtual Seance  Seance  { get; set; }
    public Recitation()
    {
        Seance = new Seance();
    }
}