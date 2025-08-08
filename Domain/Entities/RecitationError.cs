namespace MadrasatyBackend.Domain.Entities;

public class RecitationError
{
    public int Id           { get; set; }
    public int RecitationId { get; set; }

    public int    Aya        { get; set; }  // 5
    public string Title      { get; set; }  // ErrorType:   Madd Ghalet   |       Mouch hafedh
    public string ErrorCodes { get; set; }  //              دش,خش       |       ""

    //public virtual Recitation Recitation { get; set; }
    public virtual ICollection<RecitationError> RecitationErrors { get; set; }

}