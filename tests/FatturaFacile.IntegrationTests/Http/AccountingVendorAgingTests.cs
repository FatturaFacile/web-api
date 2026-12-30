// <copyright file="AccountingVendorAgingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.CountryReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AccountingVendorAgingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Index_ReportsTheAgingOfTheOpenSupplierInvoices()
    {
        var world = await SeedEuroWorldAsync("VaAging");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(VendorAgingRoot + "?as_of_date=2026-12-01");
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Vendor aging retrieved successfully", json.GetProperty("message").GetString());
        Assert.Equal(("2026-12-01", "366.00"), (data.GetProperty("as_of").GetString(), data.GetProperty("total_open").GetString()));
        Assert.Equal(world.Supplier.ToString(), Assert.Single(data.GetProperty("suppliers").EnumerateArray()).GetProperty("supplier_id").GetString());
    }

    [Fact]
    public async Task Index_WithoutADayAgesAsOfToday()
    {
        var world = await SeedEuroWorldAsync("VaToday");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(VendorAgingRoot);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("366.00", data.GetProperty("total_open").GetString());
    }

    [Fact]
    public async Task Index_CanBeRestrictedToASupplier()
    {
        var world = await SeedEuroWorldAsync("VaSupplier");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{VendorAgingRoot}?as_of_date=2026-12-01&supplier_id={world.Supplier}");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, data.GetProperty("suppliers").GetArrayLength());
    }

    [Theory]
    [InlineData("?as_of_date=01/12/2026", "as_of_date")]
    [InlineData("?supplier_id=nope", "supplier_id")]
    public async Task Index_RejectsMalformedInputWith422(string query, string field)
    {
        var world = await factory.SeedPayablesWorldAsync("VaInvalid" + field.Length.ToString(CultureInfo.InvariantCulture));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(VendorAgingRoot + query);
        var keys = (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal([field], keys);
    }

    [Fact]
    public async Task Index_ASupplierThatIsNotAContactOfTheTenantIsRejectedWith422()
    {
        var world = await factory.SeedPayablesWorldAsync("VaIsolation");
        var other = await factory.SeedPayablesWorldAsync("VaIsolationOther");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await http.GetAtAsync($"{VendorAgingRoot}?supplier_id={Guid.NewGuid()}");
        using var foreign = await http.GetAtAsync($"{VendorAgingRoot}?supplier_id={other.Supplier}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        Assert.True((await foreign.ReadJsonAsync()).GetProperty("errors").TryGetProperty("supplier_id", out _));
    }

    [Fact]
    public async Task Access_NeedsAuthenticationAndTheLedgerModule()
    {
        var world = await factory.SeedLedgerWorldAsync("VaAccess");
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var anonymousRead = await anonymous.GetAtAsync(VendorAgingRoot);
        using var deniedRead = await denied.GetAtAsync(VendorAgingRoot);
        using var readerRead = await reader.GetAtAsync(VendorAgingRoot);
        using var ownerRead = await owner.GetAtAsync(VendorAgingRoot);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.OK, ownerRead.StatusCode);
    }

    [Fact]
    public async Task Reads_HonourAnIdempotencyKeyHeaderLikeAnyOtherRequest()
    {
        var world = await factory.SeedPayablesWorldAsync("VaIdempotency");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var first = new HttpRequestMessage(HttpMethod.Get, VendorAgingRoot + "?as_of_date=2026-12-01");
        first.Headers.Add("Idempotency-Key", "va-read-1");
        using var second = new HttpRequestMessage(HttpMethod.Get, VendorAgingRoot + "?as_of_date=2026-12-01");
        second.Headers.Add("Idempotency-Key", "va-read-1");

        using var one = await http.SendAsync(first);
        using var two = await http.SendAsync(second);

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (one.StatusCode, two.StatusCode));
    }

    private async Task<PayablesWorld> SeedEuroWorldAsync(string label)
    {
        // The report is in the accounting currency and the seeded supplier invoices are in euro
        var world = await factory.SeedPayablesWorldAsync(label);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await ctx.Set<Tenant>().SingleAsync(t => t.Id == world.Tenant);
            ctx.Entry(tenant).Property(t => t.DefaultCurrency).CurrentValue = "EUR";
            return await ctx.SaveChangesAsync();
        });
        return world;
    }
}
