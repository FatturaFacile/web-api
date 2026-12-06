// <copyright file="ProvisionInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables.Analytics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.Receivables;

/// <summary>
/// Registers the infrastructure of the bad debt provision.
/// </summary>
public static class ProvisionInfrastructureRegistration
{
    /// <summary>
    /// Registers the default ledger poster of the provision (<see cref="UnpostedProvisionJournalPoster"/>) unless another one
    /// is already registered.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddProvisionInfrastructure(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<IProvisionJournalPoster, UnpostedProvisionJournalPoster>();
        return services;
    }
}
