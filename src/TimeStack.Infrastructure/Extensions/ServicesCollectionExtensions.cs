using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TimeStack.Application.Common.Abstractions;
using TimeStack.Infrastructure.Identity;
using TimeStack.Infrastructure.Persistence;
using TimeStack.Infrastructure.Persistence.Infrastructure;

namespace TimeStack.Infrastructure.Extensions;

/// <summary>
/// Provides extension methods for registering infrastructure services in the dependency injection container.
/// </summary>
/// <remarks>
/// Includes infrastructure registration for the application's database context using SQL Server configuration.
/// </remarks>
public static class ServicesCollectionExtensions
{
    /// <param name="services">The service collection used to register infrastructure dependencies.</param>
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers infrastructure services, including AppDbContext configured to use SQL Server with the configured
        /// connection string.
        /// </summary>
        /// <remarks>Requires a valid connection string value for the infrastructure settings key.</remarks>
        /// <param name="configuration">
        /// The application configuration used to resolve the database connection string.
        /// </param>
        /// <returns>The same service collection so additional registrations can be chained.</returns>
        public IServiceCollection AddInfrastructure(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString(ConnectionString.SettingsKey);
            services.AddDbContext<TimeStackDbContext>((provider, options) => options.UseSqlServer(connectionString));
            services.AddInfrastructureServices();

            return services;
        }

        private IServiceCollection AddInfrastructureServices()
        {
            services.AddScoped<IUserProvisioner, UserProvisioner>();

            return services;
        }
    }
}