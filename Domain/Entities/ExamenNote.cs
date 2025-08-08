using System.ComponentModel.DataAnnotations.Schema;
using MadrasatyBackend.Domain.Entities.Users;

namespace MadrasatyBackend.Domain.Entities;

public class ExamenNote : BaseEntity
{
    [Column(Order = 0)] public int ExamenId  { get; set; }
    [Column(Order = 1)] public int StudentId { get; set; }

    public double Note        { get; set; }
    public string Observation => Note >= 15.0 ? "Excellent" : (Note >= 10.0 ? "Pass" : "Fail");

    public virtual Examen  Examen  { get; set; } = null!;
    public virtual Member Student { get; set; } = null!;
}