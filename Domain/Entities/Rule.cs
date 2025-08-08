namespace MadrasatyBackend.Domain.Entities;

public class Rule           // Program/Admission Rule
{
    public int Id              { get; set; }
    public int DisciplineId    { get; set; }

    public string  Name        { get; set; } = null!;
    public string? Description { get; set; }

    public virtual Discipline Discipline { get; set; }
}