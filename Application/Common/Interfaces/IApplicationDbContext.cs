using MadrasatyBackend.Domain.Entities;
using MadrasatyBackend.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using QuranRecitation.Data.Model;

namespace MadrasatyBackend.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<T> Set<T>() where T : class;

    public DbSet<School>     Schools     => Set<School>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Discipline> Disciplines => Set<Discipline>();
    public DbSet<Recitation> Recitations => Set<Recitation>();

    public DbSet<Course>     Courses     => Set<Course>();
    public DbSet<Classroom>  Classrooms  => Set<Classroom>();
    public DbSet<Seance>     Seances     => Set<Seance>();
    public DbSet<Examen>     Examens     => Set<Examen>();
    public DbSet<ExamenNote> ExamenNotes => Set<ExamenNote>();
    public DbSet<Moutoun>    Moutouns    => Set<Moutoun>();
    public DbSet<Tasmii>     Tasmiis     => Set<Tasmii>();
   
    public DbSet<Assiduite>  Assiduites  => Set<Assiduite>();
    public DbSet<Event>      Events      => Set<Event>();
    public DbSet<Term>       Terms       => Set<Term>();
    public DbSet<Vacance>    Vacances    => Set<Vacance>();
    public DbSet<Student>    Students    => Set<Student>();
    public DbSet<Personnel>  Personnels  => Set<Personnel>();
    public DbSet<Teacher>    Teachers    => Set<Teacher>();
    public DbSet<Poem>       Poems       => Set<Poem>();
    public DbSet<Document>   Documents   => Set<Document>();
    public DbSet<Rule>       Rules       => Set<Rule>();
    public DbSet<Role> Role => Set<Role>();

    public DbSet<MemberState> MemberStates => Set<MemberState>();
    public DbSet<MemberStatus> MemberStatuses => Set<MemberStatus>();


    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}