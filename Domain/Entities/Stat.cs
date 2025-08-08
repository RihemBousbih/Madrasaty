using MadrasatyBackend.Domain.Entities.Users;

namespace MadrasatyBackend.Domain.Entities;

public class Stat
{
    public int StudentId    { get; set; }   // SELECT Data From [Stats] Where StudentId = 25 And CourseId = 5
    public int CourseId     { get; set; }
    public int TeacherId    { get; set; }
    public int DisciplineId { get; set; }

    public int Level        { get; set; }    // = Course.Level;
    public string Data      { get; set; }    // Json/QR = Recitation/Presence Data
    /*
     * {
     *      Recitation (30): [
     *          {
     *              Date: 01/01/2022,
     *              VerseStart: 1,
     *              VerseEnd: 10,
     *              Rating: 5,
     *              Remarques: "Good boy!",
     *              Errors: [ ... ]
     *          },
     *      ]
     * }
     */

    public virtual Student Student { get; set; }
    public virtual Course  Course  { get; set; }
}