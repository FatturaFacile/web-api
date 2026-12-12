// <copyright file="WmsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the records the WMS tests point to.
/// </summary>
public static class WmsTestSupport
{
    /// <summary>
    /// Adds a shipping carrier to a tenant.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="code">The carrier code.</param>
    /// <returns>The carrier identifier.</returns>
    public static Task<Guid> AddShippingCarrierAsync(this ApiFactory factory, Guid tenantId, string code = "DHL")
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var carrier = new ShippingCarrier(code, "Carrier " + code, "manual");
            carrier.AssignTenant(tenantId);
            _ = ctx.Set<ShippingCarrier>().Add(carrier);
            _ = await ctx.SaveChangesAsync();
            return carrier.Id;
        });
    }
}
