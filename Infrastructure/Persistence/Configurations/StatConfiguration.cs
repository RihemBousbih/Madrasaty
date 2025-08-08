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
    public class StatConfiguration : IEntityTypeConfiguration<Stat>
    {
        public void Configure(EntityTypeBuilder<Stat> builder)
        {
            // Clé primaire composite
            builder.HasKey(s => new { s.StudentId, s.CourseId, s.TeacherId, s.DisciplineId });

            // Colonne Data
            builder.Property(s => s.Data)
                   .IsRequired();

            // Relations
            builder.HasOne(s => s.Student)
                   .WithMany()
                   .HasForeignKey(s => s.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(s => s.Course)
                   .WithMany()
                   .HasForeignKey(s => s.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Si tu as une FK vers Teacher ou Discipline → à ajouter.
        }
    }
}
