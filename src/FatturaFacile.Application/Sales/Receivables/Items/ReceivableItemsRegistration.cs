// <copyright file="ReceivableItemsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Registers the services of the receivable items, allocations, statements and customer ledger endpoints.
/// </summary>
public static class ReceivableItemsRegistration
{
    /// <summary>
    /// Adds the scoped services (the handlers and validators are discovered by the layer registration).
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddReceivableItems(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ReceivablesSync>();
        _ = services.AddScoped<StatementParties>();
        _ = services.AddScoped<CustomerStatementBuilder>();
        return services;
    }
}
