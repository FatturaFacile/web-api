// <copyright file="DownPaymentsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.DownPayments;

/// <summary>
/// Registers the services of down payments.
/// </summary>
public static class DownPaymentsRegistration
{
    /// <summary>Adds the down payment services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddDownPayments(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ChainSourceResolver>();
        _ = services.AddScoped<ChainLedger>();
        _ = services.AddScoped<ChainLoader>();
        _ = services.AddScoped<ChainReader>();
        _ = services.AddScoped<AdvanceEmitter>();
        _ = services.AddScoped<DepositJournal>();
        _ = services.AddScoped<DepositImputation>();
        _ = services.AddScoped<DepositService>();
        _ = services.AddScoped<AdvanceCreditNoter>();
        _ = services.AddScoped<SettlementDeductions>();
        _ = services.AddScoped<SettlementSupply>();
        _ = services.AddScoped<SettlementBlockers>();
        _ = services.AddScoped<FinalSettler>();
        return services;
    }
}
