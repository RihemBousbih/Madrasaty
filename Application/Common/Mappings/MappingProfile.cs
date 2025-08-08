using System.Reflection;
using AutoMapper;
using MadrasatyBackend.Application.Common.Models;
using MadrasatyBackend.Domain.Entities;

namespace MadrasatyBackend.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        //ApplyMappingsFromAssembly(Assembly.GetExecutingAssembly());
        ApplyMappingOfGenerics();
    }

    private void ApplyMappingOfGenerics()
    {
       // CreateMap(typeof(PaginatedList<>), typeof(PaginatedList<>))
        //    .ReverseMap();
    }

    //private void ApplyMappingsFromAssembly(Assembly assembly)
    //{
    //    var mapFromType = typeof(IMapFrom<>);
    //    var mappingMethodName = nameof(IMapFrom<object>.Mapping);

    //    bool HasInterface(Type t) => t.IsGenericType && t.GetGenericTypeDefinition() == mapFromType;

    //    // Liste des types à exclure de la génération automatique de mappings (mettre les profils manuels ici)
    //    var excludedTypes = new List<Type>()
    //{
    //    typeof(Assiduite),  // Exemple : exclure la classe Assiduite (ajuste selon ton code)
    //    // Tu peux ajouter d'autres types ici si besoin
    //};

    //    var types = assembly.GetExportedTypes()
    //        .Where(t => t.GetInterfaces().Any(HasInterface))
    //        .Where(t => !excludedTypes.Contains(t))  // Exclure les types manuellement mappés
    //        .ToList();

    //    var argumentTypes = new Type[] { typeof(Profile) };

    //    foreach (var type in types)
    //    {
    //        var instance = Activator.CreateInstance(type);

    //        var methodInfo = type.GetMethod(mappingMethodName);

    //        if (methodInfo != null)
    //        {
    //            methodInfo.Invoke(instance, new object[] { this });
    //        }
    //        else
    //        {
    //            var interfaces = type.GetInterfaces().Where(HasInterface).ToList();

    //            if (interfaces.Count > 0)
    //            {
    //                foreach (var @interface in interfaces)
    //                {
    //                    var interfaceMethodInfo = @interface.GetMethod(mappingMethodName, argumentTypes);

    //                    interfaceMethodInfo?.Invoke(instance, new object[] { this });
    //                }
    //            }
    //        }
    //    }
    //}
}