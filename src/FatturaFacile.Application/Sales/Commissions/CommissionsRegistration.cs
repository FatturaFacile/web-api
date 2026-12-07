// <copyright file="CommissionsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Registers the services of the sales commissions and targets. The handlers and validators are discovered by the scan of the
/// application layer registration; the ledger poster is <see cref="LedgerCommissionJournalPoster"/>.
/// </summary>
public static class CommissionsRegistration
{
    /// <summary>
    /// Adds the services of the commissions.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddCommissions(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<CommissionAccessGuard>();
        _ = services.AddScoped<CommissionInvoices>();
        _ = services.AddScoped<CommissionStatementPoster>();
        _ = services.AddScoped<ICommissionJournalPoster, LedgerCommissionJournalPoster>();
        return services;
    }
}
