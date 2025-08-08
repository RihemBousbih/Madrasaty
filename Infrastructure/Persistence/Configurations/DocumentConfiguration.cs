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
    public class DocumentConfiguration : IEntityTypeConfiguration<Document>

    {
        public void Configure(EntityTypeBuilder<Document> builder)
        {
            // Clé primaire -> BaseEntity => Id déjà géré

            builder.Property(d => d.Name)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(d => d.Description)
                   .HasMaxLength(500);

            builder.Property(d => d.DocumentUrl)
                   .IsRequired()
                   .HasMaxLength(500);

            // Relation FK SchoolId
            builder.HasOne(d => d.School)          // Use the navigation property
            .WithMany(s => s.Documents)    // Use the collection navigation property
            .HasForeignKey(d => d.SchoolId) // Specify the FK property explicitly
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
