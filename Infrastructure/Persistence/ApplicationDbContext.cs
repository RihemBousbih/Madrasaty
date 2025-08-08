using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Domain.Entities;
using MadrasatyBackend.Domain.Entities.Users;
using MadrasatyBackend.Infrastructure.Identity.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuranRecitation.Data.Model;
using System.Reflection;
using System.Reflection.Emit;

namespace MadrasatyBackend.Infrastructure.Persistence;

public class MadrasatyBackendDbContext : IdentityDbContext<Member,ApplicationRole,int>, IApplicationDbContext
{
    private readonly IMediator _mediator;

    public MadrasatyBackendDbContext(
        DbContextOptions<MadrasatyBackendDbContext> options,
        IMediator mediator)
        : base(options)
    {
        _mediator = mediator;
    }
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Parent> Parents => Set<Parent>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Personnel> Personnels => Set<Personnel>();

    public DbSet<School>     Schools     => Set<School>();
    public DbSet<Discipline> Disciplines => Set<Discipline>();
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
   
    public DbSet<Poem>       Poems       => Set<Poem>();
    public DbSet<Document>   Documents   => Set<Document>();
    public DbSet<Rule>       Rules       => Set<Rule>();
    public DbSet<Recitation> Recitations => Set<Recitation>();

    public DbSet<Role> Role => Set<Role>();

    public DbSet<MemberState> MemberStates => Set<MemberState>();
    public DbSet<MemberStatus> MemberStatuses => Set<MemberStatus>();



    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);


        builder.Entity<Examen>().ToTable("Examen");

        // builder.Entity<Examen>()
        //.HasOne(e => e.Teacher)
        //.WithMany(t => t.Exams)
        //.HasForeignKey(e => e.TeacherId)
        //.OnDelete(DeleteBehavior.Restrict);


       builder.Entity<Role>().ToTable("Role");


        builder.Entity<Member>()
      .ToTable("Members")
      .HasDiscriminator<string>("Discriminator")
      .HasValue<Member>("Member")
      .HasValue<Student>("Student")
      .HasValue<Parent>("Parent")
      .HasValue<Teacher>("Teacher")
      .HasValue<Personnel>("Personnel");


          builder.Entity<Assiduite>()
       .HasOne(a => a.Student)
       .WithMany(m => m.Presences)
       .HasForeignKey(a => a.StudentId)
       .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Course>()
       .HasOne(c => c.Supervisor)
       .WithMany(t => t.SupervisedCourses)  // correspond à Teacher.SupervisedCourses
       .HasForeignKey(c => c.TeacherId)
       .OnDelete(DeleteBehavior.Restrict);


       builder.Entity<Assiduite>()
       .HasKey(a => new { a.SeanceId, a.StudentId });

        builder.Entity<ExamenNote>()
       .Ignore(e => e.Id);


        builder.Entity<ExamenNote>()
       .HasKey(e => new { e.ExamenId, e.StudentId });



        builder.Entity<Term>()
    .HasMany(t => t.Students)
    .WithMany(m => m.Terms)
    .UsingEntity<Dictionary<string, object>>(
        "TermStudents",
        j => j.HasOne<Member>()
              .WithMany()
              .HasForeignKey("Student_Id"),
        j => j.HasOne<Term>()
              .WithMany()
              .HasForeignKey("Term_Id"),
        je =>
        {
            je.HasKey("Student_Id", "Term_Id");
            je.ToTable("TermStudents");
        });




        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        foreach (var relationship in builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }


        

        //AutoAssignUserId(ref builder);



        
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {

        return await base.SaveChangesAsync(cancellationToken);
    }

    //void AutoAssignUserId(ref ModelBuilder builder)
    //{
    //    builder.Entity<School>().HasQueryFilter(c => c.CreatedBy == _currentUserService.UserId);
    //    builder.Entity<Discipline>().HasQueryFilter(c => c.CreatedBy == _currentUserService.UserId);
    //    builder.Entity<Course>().HasQueryFilter(c => c.CreatedBy == _currentUserService.UserId);
    //    builder.Entity<Course>().HasQueryFilter(c => c.CreatedBy == _currentUserService.UserId);
    //    builder.Entity<Course>().HasQueryFilter(c => c.CreatedBy == _currentUserService.UserId);
    //}




   

}