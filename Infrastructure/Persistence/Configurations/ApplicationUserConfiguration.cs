using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MadrasatyBackend.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MadrasatyBackend.Infrastructure.Persistence.Configurations
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            // Définir la clé si besoin → mais IdentityUser<int> le fait déjà.
            // builder.HasKey(u => u.Id);

            // Relation obligatoire vers School
            builder.HasOne(u => u.School)
                   .WithMany() // ou WithMany(s => s.Users) si School a une collection Users
                   .HasForeignKey(u => u.SchoolId)
                   .OnDelete(DeleteBehavior.Restrict); // ou Cascade selon ton besoin

            // Exemples de contraintes de longueur
            builder.Property(u => u.FirstName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(u => u.LastName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(u => u.SkypeId)
                   .HasMaxLength(100);

            builder.Property(u => u.ParentEmail)
                   .HasMaxLength(255);

            builder.Property(u => u.Street)
                   .HasMaxLength(255);

            builder.Property(u => u.ZipCode)
                   .HasMaxLength(20);

            builder.Property(u => u.City)
                   .HasMaxLength(100);

            builder.Property(u => u.Country)
                   .HasMaxLength(100);

            builder.Property(u => u.Photo)
                   .HasMaxLength(255);
        }
    }
}

