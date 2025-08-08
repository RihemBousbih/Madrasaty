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
    public class RecitationErrorConfiguration : IEntityTypeConfiguration<RecitationError>
    {
        public void Configure(EntityTypeBuilder<RecitationError> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(e => e.ErrorCodes)
                   .HasColumnType("nvarchar(max)");

            builder.HasOne<Recitation>()
                   .WithMany() 
                   .HasForeignKey(e => e.RecitationId)
                   .OnDelete(DeleteBehavior.Cascade);
        }

    }
}
