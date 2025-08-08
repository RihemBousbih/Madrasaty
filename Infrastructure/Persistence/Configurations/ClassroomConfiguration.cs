using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MadrasatyBackend.Domain.Entities;

namespace QuranClassroom.Infrastructure.Persistence.Configurations;

public class ClassroomConfiguration : IEntityTypeConfiguration<Classroom>
{
    public void Configure(EntityTypeBuilder<Classroom> builder)
    {
        builder.HasOne(room     => room.School)
               .WithMany(school => school.Classrooms)
               .OnDelete(DeleteBehavior.Cascade);

        builder.Property(classroom => classroom.Name)
               .HasMaxLength(200)
               .IsRequired();
    }
}