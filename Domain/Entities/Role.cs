using System.ComponentModel.DataAnnotations;

namespace MadrasatyBackend.Domain.Entities;

public class Role
{
    public int    Id   { get; set; }

    [Required]
    public string Name { get; set; } = null!;
}