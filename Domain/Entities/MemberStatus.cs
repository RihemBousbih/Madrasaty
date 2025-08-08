// Représente le rôle ou le statut fonctionnel de l’utilisateur dans le système : Administrator, TeacherOn, TeacherOff, StudentOn, Parent, etc.
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace QuranRecitation.Data.Model
{
    /// <summary>
    /// Entité représentant le statut fonctionnel d'un membre dans le système.
    /// </summary>
    public class MemberStatus
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
    }

    /// <summary>
    /// Enum représentant les statuts possibles des membres dans le système.
    /// </summary>
    [DataContract(Name = "MemberStatusEnum")]
    public enum MemberStatusEnum
    {
        [EnumMember]
        None = 0,

        [EnumMember]
        [Display(Name = "Administrateur")]
        Administrator = 1,

        [EnumMember]
        [Display(Name = "Enseignant actif")]
        TeacherOn = 2,

        [EnumMember]
        [Display(Name = "Enseignant non actif")]
        TeacherOff = 3,

        [EnumMember]
        [Display(Name = "Étudiant actif")]
        StudentOn = 4,

        [EnumMember]
        [Display(Name = "Étudiant non actif")]
        StudentOff = 5,

        [EnumMember]
        [Display(Name = "Nouvelle inscription")]
        NewInscription = 6,

        [EnumMember]
        [Display(Name = "Parent")]
        Parent = 7,
    }
}
