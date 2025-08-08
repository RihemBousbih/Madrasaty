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
    public class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            // Héritage TimePeriod : StartDate/EndDate doivent être requis si pas nullables
            builder.Property(e => e.SchoolId)
                   .IsRequired();

            builder.HasOne(e => e.School)
                   .WithMany(s => s.Events) // ⚠️ Prévois un `ICollection<Event>` dans `School`
                   .HasForeignKey(e => e.SchoolId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Optionnel : Si tu veux forcer des contraintes sur TimePeriod
            // builder.Property(e => e.StartDate).IsRequired();
            // builder.Property(e => e.EndDate).IsRequired();
        }
    }
}
