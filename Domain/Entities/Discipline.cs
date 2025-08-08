namespace MadrasatyBackend.Domain.Entities;

public class Discipline : BaseEntity       // Engineering
{
    //public int   Id          { get; set; }
    public int     SchoolId    { get; set; }

    public string  Name        { get; set; } = null!;
    public string? Description { get; set; }

    public virtual ICollection<Course> Courses { get; set; }
    public virtual ICollection<Rule>   Rules   { get; set; }

    public virtual School School { get; set; }
}