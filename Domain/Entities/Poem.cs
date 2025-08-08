using System.ComponentModel.DataAnnotations.Schema;

namespace MadrasatyBackend.Domain.Entities;

public class Poem : BaseEntity
{
    public int SchoolId { get; set; }

    public string Title { get; set; } = null!;
    public string File  { get; set; } = null!;

    public virtual ICollection<Moutoun> Moutouns { get; set; }

    [ForeignKey(nameof(SchoolId))]

    public virtual School School { get; set; }
}