using Microsoft.Extensions.Configuration;
using System.IO;

namespace Framework.Core.Configuration
{
    public static class ConfigManager
    {
        private static readonly IConfigurationRoot _configuration;
        static ConfigManager()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("Configuration/appsettings.json", optional: false, reloadOnChange: true);
            _configuration = builder.Build();
        }
        public static string Get(string key) => _configuration[key];
    }
}
