using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MadrasatyBackend.Domain.Entities.Users;
using MadrasatyBackend.Infrastructure.Identity.Entities;

namespace MadrasatyBackend.Infrastructure.Persistence;

internal static class DbContextExtensions
{
    internal static void ConfigureUserProperties(this ModelBuilder builder)
    {
        builder.Entity<Member>().ToTable("Members");
        builder.Entity<ApplicationRole>().ToTable("Roles");

        builder.Entity<IdentityRoleClaim<int>>().ToTable("RoleClaims");
        builder.Entity<IdentityUserRole<int>>().ToTable("UserRoles");
        builder.Entity<IdentityUserLogin<int>>().ToTable("UserLogins");     // Third-party logins ( Google and others mailing accounts ) 
        builder.Entity<IdentityUserClaim<int>>().ToTable("UserClaims");
        builder.Entity<IdentityUserToken<int>>().ToTable("UserTokens");
    }
}