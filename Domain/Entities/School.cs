using MadrasatyBackend.Domain.Entities.Users;

namespace MadrasatyBackend.Domain.Entities;

public class School : BaseEntity
{
    // [Required]
    //public int Id { get; set; }

    //[Required]
    //[MaxLength(200)]
    //[Index("SchoolName_Index", IsUnique = true)]
    public required string Name         { get; set; } = null!;

    // TODO: Add Address Object
    //public virtual Address Address { get; set; }

    public string? Street      { get; set; }
    public string? ZipCode     { get; set; }
    public string? City        { get; set; }
    public string? Country     { get; set; }
    //public string? Photo     { get; set; }    // Convention-based (assets.madrasaty.fr/schools/<Id>.png)
    public string? CompanyName { get; set; }

    //[MaxLength(14)]
    public string? Siret   { get; set; }

    //[MaxLength(13)]
    public string? CodeTVA { get; set; }

   

    public virtual ICollection<Member> Members     { get; set; }
    public virtual ICollection<Discipline>      Disciplines { get; set; }
    public virtual ICollection<Classroom>       Classrooms  { get; set; }
    public virtual ICollection<Vacance>         Vacances    { get; set; }
    public virtual ICollection<Event>           Events      { get; set; }
    public virtual ICollection<Poem>            Poems       { get; set; }
    public virtual ICollection<Document>        Documents   { get; set; }

    // public IList<Course> Items { get; private set; } = new List<Course>();

    public School()
    {
        Members = new HashSet<Member>();
        Disciplines = new HashSet<Discipline>();
        Classrooms = new HashSet<Classroom>();
        Vacances = new HashSet<Vacance>();
        Events = new HashSet<Event>();
        Poems = new HashSet<Poem>();
        Documents = new HashSet<Document>();
    }

}