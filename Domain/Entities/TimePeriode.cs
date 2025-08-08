namespace MadrasatyBackend.Domain.Entities;

public class TimePeriod : BaseEntity
{
    public string   Name      { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate   { get; set; }
}