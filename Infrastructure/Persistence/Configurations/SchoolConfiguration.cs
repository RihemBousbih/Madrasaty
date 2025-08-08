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
    public class SchoolConfiguration : IEntityTypeConfiguration<School>
    {
        public void Configure(EntityTypeBuilder<School> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Name)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.HasIndex(s => s.Name)
                   .IsUnique();

            builder.Property(s => s.Siret)
                   .HasMaxLength(14);

            builder.Property(s => s.CodeTVA)
                   .HasMaxLength(13);

            // Relations : souvent EF les gère automatiquement via navigation
            // mais tu peux préciser le DeleteBehavior si nécessaire
            builder.HasMany(s => s.Members)
                   .WithOne(u => u.School)
                   .HasForeignKey(u => u.SchoolId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Idem pour Discipline, Classroom, etc. selon ton besoin.
        }
    }
}
