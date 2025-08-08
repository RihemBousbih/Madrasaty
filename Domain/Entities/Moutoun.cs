namespace MadrasatyBackend.Domain.Entities;

public class Moutoun : Recitation
{
    public int PoemId        { get; set; }
    public virtual Poem Poem { get; set; } = null!;
}