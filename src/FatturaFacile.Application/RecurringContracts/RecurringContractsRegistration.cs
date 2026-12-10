// <copyright file="RecurringContractsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Billing;
using FatturaFacile.Application.RecurringContracts.Contracts;
using FatturaFacile.Application.RecurringContracts.Indexation;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.RecurringContracts;

/// <summary>
/// Registers the services of the recurring contracts.
/// </summary>
public static class RecurringContractsRegistration
{
    /// <summary>Adds the recurring contract services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddRecurringContracts(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<RecurringContractCatalogue>();
        _ = services.AddScoped<RecurringContractPresenter>();
        _ = services.AddScoped<RecurringContractWriter>();
        _ = services.AddScoped<ContractIndexationService>();
        _ = services.AddScoped<ContractInvoiceFactory>();
        _ = services.AddScoped<RecurringBillingService>();
        _ = services.AddScoped<BillingRunPresenter>();
        return services;
    }
}
