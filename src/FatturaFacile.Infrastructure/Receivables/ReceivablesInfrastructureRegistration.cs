// <copyright file="ReceivablesInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables.Items;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.Receivables;

/// <summary>
/// Registers the infrastructure of the receivables module.
/// </summary>
public static class ReceivablesInfrastructureRegistration
{
    /// <summary>
    /// Adds the default statement exporter (a replaceable stub that answers 503).
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddReceivablesInfrastructure(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<ICustomerStatementExporter, UnavailableCustomerStatementExporter>();
        return services;
    }
}
