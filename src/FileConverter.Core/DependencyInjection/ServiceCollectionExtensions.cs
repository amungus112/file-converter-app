using FileConverter.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FileConverter.Core.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFileConverterCore(this IServiceCollection services)
    {
        services.AddOptions();
        services.AddLogging();
        services.AddSingleton<IConversionService, ConversionService>();

        return services;
    }
}
