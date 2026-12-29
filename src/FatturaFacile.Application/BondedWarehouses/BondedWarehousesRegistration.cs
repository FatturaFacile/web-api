// <copyright file="BondedWarehousesRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Dependency injection registration for the bonded warehouse services.
/// </summary>
public static class BondedWarehousesRegistration
{
    /// <summary>Adds the bonded warehouse services to the container.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddBondedWarehouses(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddOptions<BondedWarehousesOptions>();
        _ = services.AddScoped<CguGuaranteeService>();
        _ = services.AddScoped<BondedMrnLotRegistrar>();
        _ = services.AddScoped<MrnProposalConfirmer>();
        _ = services.AddScoped<BondedViews>();
        _ = services.AddScoped<VatDepotRegister>();
        _ = services.AddScoped<VatSelfInvoiceIssuer>();
        _ = services.AddScoped<WarehouseStockReader>();
        return services;
    }
}
