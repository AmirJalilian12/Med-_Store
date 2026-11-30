
using Mapster;
using System.Reflection;

namespace Application.Common.Mapping;

public class MappingProfile
{
    public static void ApplyMappingsFromAssembly(
        TypeAdapterConfig config,
        Assembly assembly)
    {
        var mapFromType = typeof(IMapFrom<>);

        var mappingMethodName = nameof(IMapFrom<object>.Mapping);

        bool HasInterface(Type type) =>
            type.IsGenericType &&
            type.GetGenericTypeDefinition() == mapFromType;

        var types = assembly
            .GetExportedTypes()
            .Where(type => type.GetInterfaces().Any(HasInterface))
            .ToList();

        var argumentTypes = new[] { typeof(TypeAdapterConfig) };

        foreach (var type in types)
        {
            var instance = Activator.CreateInstance(type);

            if (instance == null)
                continue;

            var methodInfo = type.GetMethod(mappingMethodName);

            if (methodInfo != null)
            {
                methodInfo.Invoke(instance, new object[] { config });
            }
            else
            {
                var interfaces = type
                    .GetInterfaces()
                    .Where(HasInterface)
                    .ToList();

                foreach (var interfaceMethodInfo in interfaces.Select(
                    @interface => @interface.GetMethod(
                        mappingMethodName,
                        argumentTypes)))
                {
                    interfaceMethodInfo?.Invoke(
                        instance,
                        new object[] { config });
                }
            }
        }
    }
}
