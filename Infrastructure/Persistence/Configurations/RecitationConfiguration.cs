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
    internal class RecitationConfiguration : IEntityTypeConfiguration<Recitation>
    {
        public void Configure(EntityTypeBuilder<Recitation> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Remarques)
                   .IsRequired();

            builder.Property(r => r.Errors)
                   .HasColumnType("nvarchar(max)");



            builder.HasOne(r => r.Student)                 // utiliser Student, pas Member
                .WithMany(s => s.Recitations)           // ICollection<Recitation> dans Member
                .HasForeignKey(r => r.StudentId)        // StudentId comme FK
                .OnDelete(DeleteBehavior.Cascade);


            builder.HasOne(r => r.Seance)
                   .WithMany(s => s.Recitations)  // ⚠️ Ajouter ICollection<Recitation> côté Seance !
                   .HasForeignKey(r => r.SeanceId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
