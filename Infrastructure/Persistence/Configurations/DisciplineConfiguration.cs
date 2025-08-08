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
    public class DisciplineConfiguration : IEntityTypeConfiguration<Discipline>
    {
        public void Configure(EntityTypeBuilder<Discipline> builder)
        {
            // Clé primaire -> BaseEntity => déjà géré
            // builder.HasKey(d => d.Id);  // optionnel car BaseEntity

            // Propriétés
            builder.Property(d => d.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(d => d.Description)
                   .HasMaxLength(500);

            // Relation Discipline → School (FK)
            builder.HasOne(d => d.School)
                   .WithMany(s => s.Disciplines) // ⚠️ Vérifie que School a un ICollection<Discipline>
                   .HasForeignKey(d => d.SchoolId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relations Discipline → Courses
            builder.HasMany(d => d.Courses)
                   .WithOne(c => c.Discipline)
                   .HasForeignKey(c => c.DisciplineId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relations Discipline → Rules
            builder.HasMany(d => d.Rules)
                   .WithOne(r => r.Discipline)
                   .HasForeignKey(r => r.DisciplineId)
                   .OnDelete(DeleteBehavior.Cascade);
        }

    }
}
