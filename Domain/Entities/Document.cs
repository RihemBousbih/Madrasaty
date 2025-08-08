using System.ComponentModel.DataAnnotations.Schema;

namespace MadrasatyBackend.Domain.Entities;

public class Document : BaseEntity
{
   // public int Id       { get; set; }
    public int SchoolId { get; set; }
    public string Name        { get; set; }
    public string Description { get; set; }
    public string DocumentUrl { get; set; }

    
    [ForeignKey(nameof(SchoolId))]
    public virtual School School { get; set; }
}


// Exercise : doc
// SchooleDoc : doc

// DbSet<Exercise>
// exeRepo.GetAll()