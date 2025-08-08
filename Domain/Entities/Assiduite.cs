using System.ComponentModel.DataAnnotations.Schema;
using MadrasatyBackend.Domain.Entities.Users;

namespace MadrasatyBackend.Domain.Entities;

public class Assiduite 
{
    [Column(Order = 0)]
    public int  SeanceId  { get; set; }

    [Column(Order = 1)]
    public int  StudentId { get; set; }

    public bool Present   { get; set; }

    public virtual Seance  Seance  { get; set; } = null!;
    public virtual Member Student { get; set; } = null!;

}