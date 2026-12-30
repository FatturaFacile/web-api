// <copyright file="WmsPickingLookupsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The lookups of the picking forms: the active carriers and the stock item categories of the company.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class WmsPickingLookupsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Lookups = "/api/v1/wms/picking/lookups";

    [Fact]
    public async Task Index_ListsTheActiveCarriersAndTheCategoriesByName_OfTheCompanyOnly()
    {
        var world = await factory.SeedInvoicingWorldAsync("WplList");
        var other = await factory.SeedInvoicingWorldAsync("WplListOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await factory.AddShippingCarrierAsync(world.Tenant, "ZED");
        _ = await factory.AddShippingCarrierAsync(world.Tenant, "ABC");
        var retired = await factory.AddShippingCarrierAsync(world.Tenant, "OLD");
        _ = await factory.AddShippingCarrierAsync(other.Tenant, "FOREIGN");
        _ = await factory.AddStockItemAsync(world.Tenant, "SKU-2");
        _ = await factory.AddStockItemAsync(world.Tenant, "SKU-1");
        _ = await factory.AddStockItemAsync(other.Tenant, "SKU-X");
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var carrier = await ctx.Set<ShippingCarrier>().IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == retired);
            carrier!.Describe("Retired", null, null, isActive: false);
            return await ctx.SaveChangesAsync();
        });

        using var response = await client.GetAtAsync(Lookups);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = await response.ReportDataAsync();
        Assert.Equal(["ABC", "ZED"], data.GetProperty("carriers").EnumerateArray().Select(c => c.GetProperty("code").GetString()));
        Assert.Equal(["Carrier ABC", "Carrier ZED"], data.GetProperty("carriers").EnumerateArray().Select(c => c.GetProperty("name").GetString()));
        Assert.Equal(["C-SKU-1", "C-SKU-2"], data.GetProperty("categories").EnumerateArray().Select(c => c.GetProperty("code").GetString()));
    }

    [Fact]
    public async Task Index_NeedsAccessToTheWmsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("WplAccess");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "WplDenied", TenantRoles.Member, "deny:wms");
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var deniedLookups = await denied.GetAtAsync(Lookups);
        using var readerLookups = await reader.GetAtAsync(Lookups);
        using var anonymousLookups = await anonymous.GetAtAsync(Lookups);

        Assert.Equal(HttpStatusCode.Forbidden, deniedLookups.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerLookups.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousLookups.StatusCode);
    }
}
