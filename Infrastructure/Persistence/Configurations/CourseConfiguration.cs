using MadrasatyBackend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MadrasatyBackend.Infrastructure.Persistence.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.HasOne(course    => course.Supervisor)
               .WithMany(teacher => teacher.SupervisedCourses)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(course       => course.Discipline)
               .WithMany(discipline => discipline.Courses)
               .OnDelete(DeleteBehavior.Cascade);

        builder.Property(t => t.Name)
               .HasMaxLength(200)
               .IsRequired();
    }
}