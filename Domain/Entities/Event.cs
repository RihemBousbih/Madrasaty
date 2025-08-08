namespace MadrasatyBackend.Domain.Entities;

public class Event : TimePeriod
{
    // public int Role { get; set; }       // MemberStatusEnum
    public int    SchoolId { get; set; }
    public School School   { get; set; }
    public string Name { get; set; }

}