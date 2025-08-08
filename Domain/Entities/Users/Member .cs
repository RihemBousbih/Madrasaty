using Microsoft.AspNetCore.Identity;
using QuranRecitation.Data.Model;

namespace MadrasatyBackend.Domain.Entities.Users;

using System.Collections.Generic;


// Add profile data for application users by adding properties to the ApplicationUser class
public class Member : IdentityUser<int>  // BaseEntity
{
    public int?     SchoolId     { get; set; }

    public string  FirstName    { get; set; } = null!;
    public UserType Type { get; set; }

    public string Login { get; set; }

    public string  LastName     { get; set; } = null!;
    public string? SkypeId      { get; set; }
    public string? ParentEmail  { get; set; }
    public string? Street       { get; set; }
    public string? ZipCode      { get; set; }
    public string? City         { get; set; }
    public string? Country      { get; set; }
    public bool    Female       { get; set; } = false;
    public DateTime? BirthDate  { get; set; }
    public DateTime  CreatedOn  { get; set; } = DateTime.UtcNow;


    public string FullName => FirstName + " " + LastName;




    public int Status { get; set; }                // <-- Ajouté si nécessaire
    public MemberStatesEnum State { get; set; }    // <-- Ajouté si nécessaire

     public string? Photo { get; set; }


    public virtual ICollection<Assiduite> Presences { get; set; } = new List<Assiduite>();

    public ICollection<Term> Terms { get; set; }

    public virtual ICollection<ExamenNote> Notes { get; set; } = new List<ExamenNote>();

    public virtual ICollection<Recitation> Recitations { get; set; } = new List<Recitation>();




    //public MemberStatesEnum State { get; set; }

    // TODO: MemberStatus = Role management. Switch to use *Roles* Tables
    // public int Status { get; set; }

    public virtual School School { get; set; } = null!;
}