using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MadrasatyBackend.Domain.Entities.Users;

namespace MadrasatyBackend.Infrastructure.Persistence.Configurations;

public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.HasMany(teacher => teacher.SupervisedCourses)
               .WithOne(teacher => teacher.Supervisor)
               .OnDelete(DeleteBehavior.NoAction);
    }
}