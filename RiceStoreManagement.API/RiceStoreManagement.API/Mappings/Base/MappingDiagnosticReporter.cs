using AutoMapper;
using Microsoft.Extensions.Logging;

namespace RiceStoreManagement.API.Mappings.Base
{
    /// <summary>
    /// Logs mapping summaries at startup for diagnostics.
    /// </summary>
    public static class MappingDiagnosticReporter
    {
        public static void Report(IMapper mapper, ILogger logger)
        {
            var typeMaps = mapper.ConfigurationProvider.GetType()
                .GetProperty("TypeMapConfigs", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?
                .GetValue(mapper.ConfigurationProvider) as IEnumerable<object>;

            if (typeMaps == null)
            {
                logger.LogWarning("⚠️ Unable to inspect AutoMapper type maps (API changed in this version).");
                return;
            }

            logger.LogInformation("🧭 Registered AutoMapper mappings:");
            foreach (var map in typeMaps)
                logger.LogInformation(" - {Map}", map.ToString());
        }
    }
}
