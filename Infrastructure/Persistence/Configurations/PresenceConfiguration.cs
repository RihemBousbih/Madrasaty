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
    public class PresenceConfiguration : IEntityTypeConfiguration<Presence>
    {
        public void Configure(EntityTypeBuilder<Presence> builder)
        {
            builder.HasKey(p => new { p.CourseId, p.StudentId });

            builder.Property(p => p.Present)
                   .IsRequired();

            builder.HasOne(p => p.Course)
                   .WithMany(c => c.Presences) 
                   .HasForeignKey(p => p.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Si tu décommentes la relation `Student` :
            // builder.HasOne(p => p.Student)
            //        .WithMany(s => s.Presences) // ⚠️ Ajoute `ICollection<Presence>` côté `Student` si pas encore fait !
            //        .HasForeignKey(p => p.StudentId)
            //        .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
