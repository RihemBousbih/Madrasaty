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
    public class VacanceConfiguration : IEntityTypeConfiguration<Vacance>
    {
        public void Configure(EntityTypeBuilder<Vacance> builder)
        {
            builder.HasOne(v => v.School)
                   .WithMany(s => s.Vacances)
                   .HasForeignKey(v => v.SchoolId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(v => v.Recurrence)
                   .IsRequired();
        }
    }
}
