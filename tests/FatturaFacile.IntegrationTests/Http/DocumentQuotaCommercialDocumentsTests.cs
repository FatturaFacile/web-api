// <copyright file="DocumentQuotaCommercialDocumentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class DocumentQuotaCommercialDocumentsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Quota = "/api/v1/settings/document-quota";

    [Fact]
    public async Task Used_CountsTheSaleDocumentsOfTheYearOfTheTenantIncludingDeletedOnes()
    {
        var world = await factory.SeedPurchasesWorldAsync("QuotaCommercial");
        var year = DateTime.UtcNow.Year;
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await ctx.Tenants.SingleAsync(t => t.Id == world.Tenant);
            tenant.ChangeDocumentQuotaPoints(100m);
            return await ctx.SaveChangesAsync();
        });
        _ = await factory.AddCommercialDocumentAsync(world.Tenant, "SALE-1", year);
        _ = await factory.AddCommercialDocumentAsync(world.Tenant, "SALE-2", year);
        _ = await factory.AddCommercialDocumentAsync(world.Tenant, "SALE-DELETED", year, deleted: true);
        _ = await factory.AddCommercialDocumentAsync(world.Tenant, "SALE-LAST-YEAR", year - 1);
        _ = await factory.AddCommercialDocumentAsync(world.Tenant, "RETURN-1", year, "return");
        _ = await factory.AddCommercialDocumentAsync(world.Foreign, "SALE-FOREIGN", year);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await client.GetDataAsync(Quota);

        Assert.Equal(0.3m, data.GetProperty("used").AsDecimal());
        Assert.Equal(99.7m, data.GetProperty("remaining").AsDecimal());
        Assert.Equal(year, data.GetProperty("year").GetInt32());
    }

    [Fact]
    public async Task Used_IsZeroWithoutCommercialDocuments()
    {
        var world = await factory.SeedPurchasesWorldAsync("QuotaNone");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await client.GetDataAsync(Quota);

        Assert.Equal(0m, data.GetProperty("used").AsDecimal());
    }
}
