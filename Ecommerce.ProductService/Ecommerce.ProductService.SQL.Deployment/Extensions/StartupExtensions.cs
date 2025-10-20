using System.Reflection;
using DbUp;
using Microsoft.Extensions.Configuration;

namespace Ecommerce.ProductService.SQL.Deployment.Extensions;

public static class StartupExtensions
{
    public static IConfigurationRoot SetupConfiguration(this ConfigurationBuilder builder)
    {
        builder.SetBasePath(Directory.GetCurrentDirectory())
               .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
               .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}.json", optional: true)
               .AddEnvironmentVariables();

        string environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Local";

        if (environment == "Local")
        {
            builder.AddUserSecrets<Program>();
        }

        var configuration = builder.Build();
        return configuration;
    }

    public static void ExecuteDbUp(this IConfigurationRoot configuration)
    {
        var connectionString = configuration["ProductServiceContext"];
        var upgrader = DeployChanges.To
            .PostgresqlDatabase(connectionString)
            .WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly())
            .LogToConsole()
            .WithExecutionTimeout(TimeSpan.FromSeconds(300))
            .Build();

        var result = upgrader.PerformUpgrade();

        if (!result.Successful)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(result.Error);
            Console.ResetColor();
            Console.ReadLine();
            throw new Exception("Ecommerce.ProductService DbUp Error", result.Error);
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Database upgrade successful!");
        Console.ResetColor();
    }
}

