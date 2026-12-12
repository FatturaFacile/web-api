// <copyright file="OpenBankingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Treasury.OpenBanking;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Treasury;

/// <summary>Registers the open banking provider the configuration names.</summary>
public static class OpenBankingRegistration
{
    /// <summary>Adds the open banking provider; a driver that is not known refuses every call.</summary>
    /// <param name="services">The services.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddOpenBankingInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddOptions<OpenBankingOptions>().Bind(configuration.GetSection(OpenBankingOptions.SectionName));
        services.TryAddScoped<IOpenBankingGateway>(Create);
        return services;
    }

    private static IOpenBankingGateway Create(IServiceProvider provider)
    {
        var driver = provider.GetRequiredService<IOptions<OpenBankingOptions>>().Value.Driver;
        return string.Equals(driver, SimulatedOpenBankingGateway.Local, StringComparison.Ordinal) || string.Equals(driver, SimulatedOpenBankingGateway.Sandbox, StringComparison.Ordinal)
            ? new SimulatedOpenBankingGateway(driver, provider.GetRequiredService<IHostEnvironment>().IsProduction(), provider.GetRequiredService<IDateTimeProvider>())
            : new RefusingOpenBankingGateway();
    }
}
