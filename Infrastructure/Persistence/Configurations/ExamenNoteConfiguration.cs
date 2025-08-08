using MadrasatyBackend.Domain.Entities;
using MadrasatyBackend.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MadrasatyBackend.Infrastructure.Persistence.Configurations;

public class ExamenNoteConfiguration : IEntityTypeConfiguration<ExamenNote>
{
    public void Configure(EntityTypeBuilder<ExamenNote> builder)
    {
        builder.HasKey(x => new { x.ExamenId, x.StudentId });

        builder.Property(x => x.Note)
            .IsRequired();

        // Relation avec Examen
        builder.HasOne(x => x.Examen)
               .WithMany(e => e.Notes) // Assure-toi que Examen a bien une collection Notes
               .HasForeignKey(x => x.ExamenId)
               .OnDelete(DeleteBehavior.Cascade);

        // Relation avec Member (qui représente Student)
        builder.HasOne(x => x.Student)
       .WithMany(s => s.Notes)  // ici on précise la collection inverse
       .HasForeignKey(x => x.StudentId)
       .OnDelete(DeleteBehavior.Cascade);

    }
}

