using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MadrasatyBackend.Domain.Entities;

namespace QuranMoutoun.Infrastructure.Persistence.Configurations;

public class MoutounConfiguration : IEntityTypeConfiguration<Moutoun>
{
    public void Configure(EntityTypeBuilder<Moutoun> builder)
    {
        builder.HasOne(m      => m.Poem)
               .WithMany(poem => poem.Moutouns)
               .OnDelete(DeleteBehavior.Cascade);

        //builder.Property(m => m.Title)
        //       .HasMaxLength(200)
        //       .IsRequired();
    }
}