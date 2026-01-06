using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vendas.Integration.Http;
using Vendas.Integration.Options;
using Vendas.Integration.Persistence;
using Vendas.Integration.Services;

namespace Vendas.Integration;

public static class DependencyInjection
{
    public static IServiceCollection AddVendasIntegration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<SyncOptions>(configuration.GetSection("Sync"));
        services.Configure<ApiOptions>(configuration.GetSection("Apis"));
        services.Configure<DatabaseOptions>(configuration.GetSection("Database"));

        services.AddTransient<ApiKeyQueryHandler>();

        services.AddHttpClient<IOrigemVendasClient, OrigemVendasClient>((sp, http) =>
        {
            var api = sp.GetRequiredService<
                Microsoft.Extensions.Options.IOptions<ApiOptions>>().Value;

            http.BaseAddress = new Uri(api.OrigemBaseUrl);
            http.Timeout = TimeSpan.FromSeconds(30);
        })
        .AddHttpMessageHandler<ApiKeyQueryHandler>();

        services.AddHttpClient<IDestinoVendasClient, DestinoVendasClient>((sp, http) =>
        {
            var api = sp.GetRequiredService<
                Microsoft.Extensions.Options.IOptions<ApiOptions>>().Value;

            http.BaseAddress = new Uri(api.DestinoBaseUrl);
            http.Timeout = TimeSpan.FromSeconds(30);
        })
        .AddHttpMessageHandler<ApiKeyQueryHandler>();

        services.AddDbContext<VendasDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("Postgres"));
        });

        services.AddScoped<IVendasSyncRepository, VendasSyncRepository>();
        services.AddScoped<IVendasSyncService, VendasSyncService>();

        return services;
    }
}
