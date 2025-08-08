namespace MadrasatyBackend.Domain.Entities;

public class Classroom : BaseEntity
{
    public int    SchoolId        { get; set; }

    public string Name            { get; set; } = null!;
    public int    NumberProjector { get; set; }
    public int    NumberDesk      { get; set; }
    public int    NumberChair     { get; set; }

    public virtual ICollection<Seance> Seances { get; set; }

    public virtual School School  { get; set; }
}