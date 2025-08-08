using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MadrasatyBackend.Domain.Entities.Users;

namespace MadrasatyBackend.Infrastructure.Persistence.Configurations;

//public class StudentConfiguration : IEntityTypeConfiguration<Student>
////{
//    public void Configure(EntityTypeBuilder<Member*> builder)
//    {
//        //builder.HasMany(student => student.Courses)
//        //       .WithMany(course  => course.Students)
//        //       .UsingEntity("StudentCourse", t => t. );
//               // OnDelete(DeleteBehavior.Cascade);

//        builder.HasMany(student    => student.Recitations)
//               .WithOne(recitation => recitation.Member)
//               .IsRequired()
//               .OnDelete(DeleteBehavior.Cascade);

//        //builder.HasMany(student   => student.Presences)
//        //       .WithOne(assiduite => assiduite.Student)
//        //       .IsRequired()
//        //       .OnDelete(DeleteBehavior.Cascade);

//        builder.Property(student => student.FirstName)
//               .HasMaxLength(200)
//               .IsRequired();

//        builder.Property(student => student.LastName)
//               .HasMaxLength(200)
//               .IsRequired();
//    }
//}