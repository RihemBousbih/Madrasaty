using MadrasatyBackend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MadrasatyBackend.Infrastructure.Persistence.Configurations;

public class AssiduiteConfiguration : IEntityTypeConfiguration<Assiduite>
{
    public void Configure(EntityTypeBuilder<Assiduite> builder)
    {
        builder.HasOne(presence => presence.Seance)
               .WithMany(seance => seance.Presences)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(presence  => presence.Student)
               .WithMany(student => student.Presences)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasKey(presence => new { presence.SeanceId, presence.StudentId });

        //builder.Property(presence => presence.Present)
        //    .IsRequired();
    }
}