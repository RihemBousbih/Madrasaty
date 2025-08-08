namespace MadrasatyBackend.Domain.Entities
{
    public class Vacance : TimePeriod
    {
        public int Recurrence { get; set; } = 365;       // Number of days (365 → Term = 1 year, 180 → Term = Semester, ...)
        public int SchoolId   { get; set; }
        public virtual School School { get; set; }
    }
}