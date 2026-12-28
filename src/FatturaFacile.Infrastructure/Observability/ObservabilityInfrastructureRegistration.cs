// <copyright file="ObservabilityInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Observability;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Infrastructure.Observability;

/// <summary>Registers the database and network adapters of the observability module.</summary>
public static class ObservabilityInfrastructureRegistration
{
    /// <summary>Adds the adapters.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same instance.</returns>
    public static IServiceCollection AddObservabilityInfrastructure(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddHttpClient(HttpConnectorProbe.ClientName, client =>
            {
                client.DefaultRequestHeaders.UserAgent.ParseAdd("FatturaFacile-StatusProbe/1.0");
                client.DefaultRequestHeaders.Accept.ParseAdd("*/*");
            })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false, CheckCertificateRevocationList = true });
        return services
            .AddSingleton<QueryProfilingInterceptor>()
            .AddSingleton<IConnectorProbe, HttpConnectorProbe>()
            .AddScoped<IDatabaseGaugeReader, DatabaseGaugeReader>()
            .AddScoped<IQueryPlanner, PostgresQueryPlanner>()
            .AddScoped<IStatementStatistics, PostgresStatementStatistics>();
    }
}
