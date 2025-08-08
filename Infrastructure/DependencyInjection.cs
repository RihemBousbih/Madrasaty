using MadrasatyBackend.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MadrasatyBackend.Infrastructure.Persistence;
using MadrasatyBackend.Infrastructure.UnitOfWorks;



namespace MadrasatyBackend.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Ici on configure le DbContext avec la chaîne de connexion
            services.AddDbContext<MadrasatyBackendDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // Enregistre aussi d'autres services liés à Infrastructure (ex: IUnitOfWork)
            services.AddScoped<IUnitOfWork, UnitOfWorkss>();

            return services;
        }
    }
}
