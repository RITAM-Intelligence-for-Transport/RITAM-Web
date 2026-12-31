using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RITAM.Infrastructure.Persistence;

namespace RITAM.Infrastructure
{
    public static class DependencyInjection
    {
        private const string ConnectionStringName = "RitamDatabase";

        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString(ConnectionStringName);

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"Connection string '{ConnectionStringName}' is not configured. " +
                    $"Set 'ConnectionStrings:{ConnectionStringName}' using user secrets or the " +
                    $"'ConnectionStrings__{ConnectionStringName}' environment variable.");
            }

            services.AddDbContext<RitamDbContext>(options =>
                options.UseNpgsql(connectionString, npgsql => npgsql.UseNetTopologySuite()));

            return services;
        }
    }
}
