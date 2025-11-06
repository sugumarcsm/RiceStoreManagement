using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace RiceStoreManagement.API.Mappings.Base
{
    /// <summary>
    /// Enterprise-grade AutoMapper configuration with validation and logging.
    /// </summary>
    public static class AutoMapperRegistrar
    {
        public static IServiceCollection AddApplicationMappings(this IServiceCollection services)
        {
            RegisterAutoMapperServices(services);

            // Optional validation for startup diagnostics
            using var provider = services.BuildServiceProvider();
            var mapper = provider.GetRequiredService<IMapper>();
            var logger = provider.GetService<ILoggerFactory>()?.CreateLogger("AutoMapperStartup");

            try
            {
                mapper.ConfigurationProvider.AssertConfigurationIsValid();
                logger?.LogInformation("✅ AutoMapper configuration validated successfully.");
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "❌ AutoMapper configuration validation failed!");
                throw;
            }

            return services;
        }

        private static void RegisterAutoMapperServices(IServiceCollection services) =>
            // ✅ No ambiguity here, clean and modern syntax
            services.AddAutoMapper(static cfg =>
            {
                cfg.AllowNullCollections = true;
                cfg.ShouldMapProperty = p => p.GetMethod.IsPublic || p.GetMethod.IsAssembly;
            }, Assembly.GetExecutingAssembly());
    }
}
