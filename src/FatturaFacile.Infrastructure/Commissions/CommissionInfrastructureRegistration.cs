// <copyright file="CommissionInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Commissions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.Commissions;

/// <summary>
/// Registers the infrastructure of the sales commissions.
/// </summary>
public static class CommissionInfrastructureRegistration
{
    /// <summary>
    /// Registers the default ledger poster of the commissions (<see cref="UnpostedCommissionJournalPoster"/>) unless another one
    /// is already registered.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddCommissionInfrastructure(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<ICommissionJournalPoster, UnpostedCommissionJournalPoster>();
        return services;
    }
}
