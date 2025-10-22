using Microsoft.Extensions.Configuration;
using System.IO;

namespace Framework.Utilities
{
    public static class ConfigReader
    {
        private static IConfigurationRoot configuration;

        static ConfigReader()
        {
            // Set up configuration builder to read appsettings.json from output folder
            configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory()) // working directory at runtime
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }

        // Properties to access config values
        public static string BaseUrl => configuration["baseUrl"];
        public static string Username => configuration["username"];
        public static string Password => configuration["password"];
    }
}
