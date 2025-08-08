using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace QuranRecitation.Data.Model
{
    // Etat utilisateur (rejected, approved, ...)
    public class MemberState
    {
        [Key]
        public int Id { get; set; }
        public string Wording { get; set; }     // = State (rejected, approved, ...)
    }

    [DataContract(Name = "MemberStatesEnum")]
    public enum MemberStatesEnum
    {
        [Display(Name = "Inprogress")]
        Inprogress = 0,
        [Display(Name = "Approved")]
        Approved,
        [Display(Name = "Rejected")]
        Rejected,

    }
}