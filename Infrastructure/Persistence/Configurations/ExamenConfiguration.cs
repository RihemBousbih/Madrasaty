using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MadrasatyBackend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MadrasatyBackend.Infrastructure.Persistence.Configurations
{
    public class ExamenConfiguration : IEntityTypeConfiguration<Examen>
    {

        public void Configure(EntityTypeBuilder<Examen> builder)
        {
            // FK : Term
            builder.HasOne(e => e.Term)
                   .WithMany(t => t.Exams) // ⚠️ Ajoute `ICollection<Examen>` dans Term si tu ne l’as pas
                   .HasForeignKey(e => e.TermId)
                   .OnDelete(DeleteBehavior.Cascade);

            // FK : Course
            builder.HasOne(e => e.Course)
                   .WithMany(c => c.Exams) // ⚠️ Ajoute `ICollection<Examen>` dans Course si besoin
                   .HasForeignKey(e => e.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);

            // FK : Teacher (Teacher)
            builder.HasOne(e => e.Teacher)
        .WithMany(t => t.Exams)   // <-- explicitly mention navigation property
        .HasForeignKey(e => e.TeacherId)
        .OnDelete(DeleteBehavior.Restrict);

            // Si tu veux un index sur IsDeleted (soft delete)
            builder.HasIndex(e => e.IsDeleted);
        }

    }
}
