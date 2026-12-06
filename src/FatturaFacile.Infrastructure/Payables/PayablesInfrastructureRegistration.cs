// <copyright file="PayablesInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payables;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.Payables;

/// <summary>
/// Registers the infrastructure of the accounts payable module.
/// </summary>
public static class PayablesInfrastructureRegistration
{
    /// <summary>
    /// Adds the default aging exporter (a replaceable stub that answers 503) and the default compliance gate (it lets every
    /// payment through).
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddPayablesInfrastructure(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<IPayablesAgingExporter, UnavailablePayablesAgingExporter>();
        services.TryAddScoped<ISupplierComplianceGate, OpenSupplierComplianceGate>();
        return services;
    }
}
