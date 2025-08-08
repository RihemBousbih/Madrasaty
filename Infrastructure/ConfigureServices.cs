using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Domain.Entities.Users;
using MadrasatyBackend.Infrastructure.Identity;
using MadrasatyBackend.Infrastructure.Identity.Entities;
using MadrasatyBackend.Infrastructure.Persistence;
using MadrasatyBackend.Infrastructure.Persistence.Seed;
using MadrasatyBackend.Infrastructure.Services;

using MadrasatyBackend.Infrastructure.UnitOfWorks;
using MadrasatyBackend.Infrastructure.UnitOfWork;
using Microsoft.AspNetCore.Identity;



namespace Microsoft.Extensions.DependencyInjection;

public static class ConfigureServices
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {

        // ✅ Configurer DbContext avec SQL Server et la chaîne de connexion du fichier de config
        services.AddDbContext<MadrasatyBackendDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                builder => builder.MigrationsAssembly(typeof(MadrasatyBackendDbContext).Assembly.FullName)
            )
        );

        // ✅ Injection de l'abstraction IApplicationDbContext liée au DbContext concret
        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<MadrasatyBackendDbContext>());

        // ✅ Service pour initialiser la base de données (migrations + seed)
        services.AddScoped<ApplicationDbContextInitialiser>();

        // ✅ Configuration Identity avec Member et ApplicationRole
        services.AddIdentity<Member, ApplicationRole>(options =>
        {
            // Configuration des règles de mot de passe (exemple)
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;
        })
        .AddEntityFrameworkStores<MadrasatyBackendDbContext>() // Lier Identity à EF Core via DbContext
        .AddDefaultTokenProviders(); // Ajout des providers pour tokens (reset password, etc.)

        // ✅ Services utilitaires pour l'application
        services.AddTransient<IDateTime, DateTimeService>();
        services.AddTransient<IIdentityService, IdentityService>();

        // ✅ Configuration de l'authentification (par défaut)
        services.AddAuthentication();

        // ✅ Configuration des politiques d'autorisation
        services.AddAuthorization(options =>
        {
            options.AddPolicy("CanPurge", policy =>
                policy.RequireRole("Administrator"));
        });

        // ✅ Injection des services génériques pour le CRUD et UnitOfWork
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWorkss>();
        services.AddScoped<IRBAC, RbacService>();

        // Retourner la collection de services configurée
        return services;
    }
}

