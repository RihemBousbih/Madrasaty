using MadrasatyBackend.Domain.Entities.Users;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadrasatyBackend.Domain.Entities;

public class Presence
{
    [Key, Column(Order = 0)]
    public int CourseId { get; set; }

    [Key, Column(Order = 1)]
    public int StudentId { get; set; }

    public bool Present { get; set; }

    [ForeignKey("CourseId")]
    public virtual Course Course { get; set; }
    
    [ForeignKey(nameof(StudentId))]
    public Student Student { get; set; }


    //[ForeignKey("StudentId")]
    //public virtual Member Student { get; set; }
}