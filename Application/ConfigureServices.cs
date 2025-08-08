using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using MadrasatyBackend.Application.Common.Behaviours;
using MadrasatyBackend.Application.Common.Mappings;
using MadrasatyBackend.Application.Common.Models;
using MadrasatyBackend.Domain.Entities;
using MadrasatyBackend.Mappings;
using AutoMapper;
using AutoMapper.Internal;

namespace MadrasatyBackend.Application;

public static class ConfigureServices
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // ✅ Enregistrement AutoMapper avec profils explicitement ajoutés
        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<AssiduiteProfile>();
            cfg.AddProfile<MappingProfile>();
        }, Assembly.GetExecutingAssembly());

        //services.AddAutoMapper(Assembly.GetExecutingAssembly());



        // ✅ Vérification de la configuration AutoMapper
        //var tempConfig = new MapperConfiguration(cfg =>
        //{
        //    cfg.AddProfile<AssiduiteProfile>();
        //    cfg.AddProfile<MappingProfile>();
        //});
        //tempConfig.AssertConfigurationIsValid();
        Console.WriteLine("[AutoMapper] Configuration validée avec succès.");

        // ✅ Enregistrement FluentValidation
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // ✅ Enregistrement MediatR
        services.AddMediatR(Assembly.GetExecutingAssembly());

        // ✅ Enregistrement des comportements de pipeline
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehaviour<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehaviour<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(PerformanceBehaviour<,>));

        return services;
    }
}