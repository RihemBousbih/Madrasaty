using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MadrasatyBackend.Domain.Entities;

namespace QuranSeance.Infrastructure.Persistence.Configurations;

public class SeanceConfiguration : IEntityTypeConfiguration<Seance>
{
    public void Configure(EntityTypeBuilder<Seance> builder)
    {
        builder.HasMany(seance     => seance.Recitations)
               .WithOne(recitation => recitation.Seance)
               .IsRequired()
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(seance => seance.Classroom)
               .WithMany(room => room.Seances)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(seance   => seance.Course)
               .WithMany(course => course.Seances)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(seance => seance.Term)
               .WithMany(term => term.Seances)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(seance    => seance.Teacher)
               .WithMany(teacher => teacher.Seances)
               .OnDelete(DeleteBehavior.SetNull);

        builder.Property(seance => seance.Title)
               .HasMaxLength(200)
               .IsRequired();
    }
}