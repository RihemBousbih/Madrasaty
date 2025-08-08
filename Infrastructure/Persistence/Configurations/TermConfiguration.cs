using MadrasatyBackend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MadrasatyBackend.Infrastructure.Persistence.Configurations;

public class TermConfiguration : IEntityTypeConfiguration<Term>
{
    public void Configure(EntityTypeBuilder<Term> builder)
    {
        builder.HasMany(term => term.Exams)
               .WithOne(exam => exam.Term)
               .OnDelete(DeleteBehavior.Cascade);

        //builder.Property(presence => presence.Present)
        //    .IsRequired();
    }
}