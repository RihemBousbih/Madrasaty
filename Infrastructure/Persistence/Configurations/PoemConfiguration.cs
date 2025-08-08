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
    public class PoemConfiguration : IEntityTypeConfiguration<Poem>
    {
        public void Configure(EntityTypeBuilder<Poem> builder)
        {
            builder.Property(p => p.Title)
                   .IsRequired()
                   .HasMaxLength(255);

            builder.Property(p => p.File)
                   .IsRequired();

            builder.HasOne(p => p.School)
                   .WithMany(s => s.Poems)
                   .HasForeignKey(p => p.SchoolId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.Moutouns)
                   .WithOne(m => m.Poem) 
                   .HasForeignKey(m => m.PoemId) 
                   .OnDelete(DeleteBehavior.Cascade);
        }

    }
}
