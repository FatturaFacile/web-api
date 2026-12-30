// <copyright file="InventoryBookTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryBookTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/book";

    [Fact]
    public async Task Show_ReturnsTheBookAsJson_AndAsCsv()
    {
        var world = await factory.SeedInventoryWorldAsync("Book");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await OpenFiscalYearAsync(world.Tenant, DateTime.UtcNow.Year);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = DateTime.UtcNow.Year;
        var y = year.ToString(CultureInfo.InvariantCulture);

        using var json = await client.GetAtAsync($"{Root}?year={y}&warehouse_id={stock.Warehouse}");
        using var csv = await client.GetAtAsync($"{Root}?year={y}&format=csv");

        Assert.Equal(HttpStatusCode.OK, json.StatusCode);
        Assert.True((await json.ReadJsonAsync()).GetProperty("data").GetProperty("rows").GetArrayLength() >= 1);
        Assert.Equal(HttpStatusCode.OK, csv.StatusCode);
        Assert.Contains("csv", csv.Content.Headers.ContentType!.MediaType, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Show_ValidatesTheParameters()
    {
        var world = await factory.SeedInventoryWorldAsync("Book");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = DateTime.UtcNow.Year;
        var y = year.ToString(CultureInfo.InvariantCulture);

        using var missing = await client.GetAtAsync(Root);
        using var outside = await client.GetAtAsync($"{Root}?year={y}&as_of={(year - 1).ToString(CultureInfo.InvariantCulture)}-06-30");
        using var badFormat = await client.GetAtAsync($"{Root}?year={y}&format=xml");
        using var notInteger = await client.GetAtAsync($"{Root}?year=abc");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outside.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFormat.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notInteger.StatusCode);
    }

    [Fact]
    public async Task Show_CanRequireAClosedYear()
    {
        var world = await factory.SeedInventoryWorldAsync("Book");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = DateTime.UtcNow.Year;
        var y = year.ToString(CultureInfo.InvariantCulture);
        var tenant = world.Tenant;

        using var unknown = await client.GetAtAsync($"{Root}?year={y}&require_closed=true");
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var fiscal = new FiscalYear(year.ToString(CultureInfo.InvariantCulture), new DateOnly(year, 1, 1), new DateOnly(year, 12, 31));
            fiscal.AssignTenant(tenant);
            _ = ctx.Set<FiscalYear>().Add(fiscal);
            _ = await ctx.SaveChangesAsync();
            return 0;
        });
        using var stillOpen = await client.GetAtAsync($"{Root}?year={y}&require_closed=true");
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var fiscal = await ctx.Set<FiscalYear>().IgnoreQueryFilters([QueryFilterNames.Tenant]).FirstAsync(y => y.TenantId == tenant);
            fiscal.Close(DateTime.UtcNow, Guid.NewGuid());
            _ = await ctx.SaveChangesAsync();
            return 0;
        });
        using var closed = await client.GetAtAsync($"{Root}?year={y}&require_closed=true");

        Assert.True(unknown.StatusCode is HttpStatusCode.Conflict or HttpStatusCode.UnprocessableEntity or HttpStatusCode.NotFound);
        Assert.True(stillOpen.StatusCode is HttpStatusCode.Conflict or HttpStatusCode.UnprocessableEntity);
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
    }

    [Fact]
    public async Task Exports_AreStored_ListedAndDownloaded()
    {
        var world = await factory.SeedInventoryWorldAsync("Book");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await OpenFiscalYearAsync(world.Tenant, DateTime.UtcNow.Year);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var year = DateTime.UtcNow.Year;
        var y = year.ToString(CultureInfo.InvariantCulture);

        using var created = await client.PostAsJsonAsync($"{Root}/exports", new { year, warehouse_id = stock.Warehouse });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        using var list = await client.GetAtAsync($"{Root}/exports?year={y}");
        using var download = await client.GetAtAsync($"{Root}/exports/{data.Id()}/download");
        using var missing = await client.GetAtAsync($"{Root}/exports/{Guid.NewGuid()}/download");
        using var forbidden = await reader.PostAsJsonAsync($"{Root}/exports", new { year });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Contains((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray(), row => string.Equals(row.Id(), data.Id(), StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.True(download.Headers.Contains("X-Content-Checksum"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    private Task OpenFiscalYearAsync(Guid tenant, int year) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var fiscal = new FiscalYear(year.ToString(CultureInfo.InvariantCulture), new DateOnly(year, 1, 1), new DateOnly(year, 12, 31));
            fiscal.AssignTenant(tenant);
            _ = ctx.Set<FiscalYear>().Add(fiscal);
            return await ctx.SaveChangesAsync();
        });
}
