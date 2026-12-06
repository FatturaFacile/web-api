// <copyright file="LedgerSubledgersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerSubledgersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly DateOnly Posted = new(2026, 1, 15);

    [Fact]
    public async Task Customers_ListsTheOpenItemsByDueDate()
    {
        var world = await factory.SeedLedgerWorldAsync("SubCustomers");
        var customer = Guid.NewGuid();
        await SeedCustomerAsync(world.Tenant, customer, new DateOnly(2026, 3, 1), 200m);
        await SeedCustomerAsync(world.Tenant, customer, new DateOnly(2026, 2, 1), 100m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(SubledgersRoot + "/customers");
        var json = await response.ReadJsonAsync();
        var rows = json.GetProperty("data").EnumerateArray().ToList();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["2026-02-01", "2026-03-01"], rows.Select(r => r.GetProperty("due_date").GetString()));
        Assert.Equal(("100.0000", "100.0000", "EUR", "open", 0), (rows[0].GetProperty("original_amount").GetString(), rows[0].GetProperty("open_amount").GetString(), rows[0].GetProperty("currency").GetString(), rows[0].GetProperty("status").GetString(), rows[0].GetProperty("dunning_level").GetInt32()));
        Assert.Equal(customer.ToString(), rows[0].GetProperty("customer_id").GetString());
        Assert.Equal("2026-01-15", rows[0].GetProperty("posting_date").GetString());
        Assert.Equal(50, json.GetProperty("meta").GetProperty("per_page").GetInt32());
    }

    [Fact]
    public async Task Customers_FiltersByCustomerAndStatusAndSupportsTheGridProtocol()
    {
        var world = await factory.SeedLedgerWorldAsync("SubCustomerFilters");
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        await SeedCustomerAsync(world.Tenant, first, new DateOnly(2026, 2, 1), 100m);
        await SeedCustomerAsync(world.Tenant, first, new DateOnly(2026, 2, 2), 100m, status: SubledgerStatuses.Settled, openAmount: 0m);
        await SeedCustomerAsync(world.Tenant, second, new DateOnly(2026, 2, 3), 300m, dunning: 2);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var byCustomer = await http.ReadDataAsync($"{SubledgersRoot}/customers?customer_id={first}");
        var byStatus = await http.ReadDataAsync($"{SubledgersRoot}/customers?status=settled");
        using var paged = await http.GetAtAsync($"{SubledgersRoot}/customers?per_page=1");
        using var values = await http.GetAtAsync($"{SubledgersRoot}/customers?grid_values=status");
        var counts = (await values.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToDictionary(v => v.GetProperty("value").GetString()!, v => v.GetProperty("count").GetInt32(), StringComparer.Ordinal);

        Assert.Equal(2, byCustomer.GetArrayLength());
        Assert.Equal("settled", Assert.Single(byStatus.EnumerateArray()).GetProperty("status").GetString());
        Assert.Equal((1, 3, 3), ((await paged.ReadJsonAsync()).GetProperty("meta").GetProperty("per_page").GetInt32(), (await paged.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32(), (await paged.ReadJsonAsync()).GetProperty("meta").GetProperty("last_page").GetInt32()));
        Assert.Equal((2, 1), (counts["open"], counts["settled"]));
    }

    [Fact]
    public async Task Customers_OfAnotherTenantAreInvisible()
    {
        var world = await factory.SeedLedgerWorldAsync("SubCustomerIsolation");
        var other = await factory.SeedLedgerWorldAsync("SubCustomerIsolationOther");
        await SeedCustomerAsync(other.Tenant, Guid.NewGuid(), new DateOnly(2026, 2, 1), 100m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var rows = await http.ReadDataAsync(SubledgersRoot + "/customers");

        Assert.Equal(0, rows.GetArrayLength());
    }

    [Fact]
    public async Task Suppliers_ListsTheOpenItemsByDueDate()
    {
        var world = await factory.SeedLedgerWorldAsync("SubSuppliers");
        var supplier = Guid.NewGuid();
        await SeedSupplierAsync(world.Tenant, supplier, new DateOnly(2026, 3, 1), 200m);
        await SeedSupplierAsync(world.Tenant, supplier, new DateOnly(2026, 2, 1), 100m, currency: "CHF");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(SubledgersRoot + "/suppliers");
        var rows = (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["2026-02-01", "2026-03-01"], rows.Select(r => r.GetProperty("due_date").GetString()));
        Assert.Equal(("100.0000", "CHF", "open"), (rows[0].GetProperty("open_amount").GetString(), rows[0].GetProperty("currency").GetString(), rows[0].GetProperty("status").GetString()));
        Assert.Equal(supplier.ToString(), rows[0].GetProperty("supplier_id").GetString());
    }

    [Fact]
    public async Task Suppliers_FiltersBySupplierAndStatusAndSupportsTheGridProtocol()
    {
        var world = await factory.SeedLedgerWorldAsync("SubSupplierFilters");
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        await SeedSupplierAsync(world.Tenant, first, new DateOnly(2026, 2, 1), 100m);
        await SeedSupplierAsync(world.Tenant, first, new DateOnly(2026, 2, 2), 100m, status: SubledgerStatuses.Partial, openAmount: 40m);
        await SeedSupplierAsync(world.Tenant, second, new DateOnly(2026, 2, 3), 300m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var bySupplier = await http.ReadDataAsync($"{SubledgersRoot}/suppliers?supplier_id={first}");
        var byStatus = await http.ReadDataAsync($"{SubledgersRoot}/suppliers?status=partial");
        using var values = await http.GetAtAsync($"{SubledgersRoot}/suppliers?grid_values=status");
        var counts = (await values.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToDictionary(v => v.GetProperty("value").GetString()!, v => v.GetProperty("count").GetInt32(), StringComparer.Ordinal);

        Assert.Equal(2, bySupplier.GetArrayLength());
        Assert.Equal("40.0000", Assert.Single(byStatus.EnumerateArray()).GetProperty("open_amount").GetString());
        Assert.Equal((2, 1), (counts["open"], counts["partial"]));
    }

    [Fact]
    public async Task Suppliers_OfAnotherTenantAreInvisible()
    {
        var world = await factory.SeedLedgerWorldAsync("SubSupplierIsolation");
        var other = await factory.SeedLedgerWorldAsync("SubSupplierIsolationOther");
        await SeedSupplierAsync(other.Tenant, Guid.NewGuid(), new DateOnly(2026, 2, 1), 100m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var rows = await http.ReadDataAsync(SubledgersRoot + "/suppliers");

        Assert.Equal(0, rows.GetArrayLength());
    }

    [Fact]
    public async Task Anonymous_DeniedAndReadOnlyUsers_AreHandledByTheirAccess()
    {
        var world = await factory.SeedLedgerWorldAsync("SubAccess");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var anonymousCustomers = await anonymous.GetAtAsync(SubledgersRoot + "/customers");
        using var anonymousSuppliers = await anonymous.GetAtAsync(SubledgersRoot + "/suppliers");
        using var deniedCustomers = await denied.GetAtAsync(SubledgersRoot + "/customers");
        using var deniedSuppliers = await denied.GetAtAsync(SubledgersRoot + "/suppliers");
        using var readerCustomers = await reader.GetAtAsync(SubledgersRoot + "/customers");
        using var readerSuppliers = await reader.GetAtAsync(SubledgersRoot + "/suppliers");

        Assert.All(new[] { anonymousCustomers, anonymousSuppliers }, r => Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode));
        Assert.All(new[] { deniedCustomers, deniedSuppliers }, r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
        Assert.All(new[] { readerCustomers, readerSuppliers }, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
    }

    private async Task SeedCustomerAsync(Guid tenant, Guid customer, DateOnly due, decimal amount, string status = SubledgerStatuses.Open, decimal? openAmount = null, int dunning = 0)
    {
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var item = new CustomerSubledgerItem(customer, Guid.NewGuid(), Posted, due, amount);
            item.AssignTenant(tenant);
            if (openAmount is not null)
            {
                item.Settle(openAmount.Value, status);
            }

            if (dunning > 0)
            {
                item.RecordDunning(dunning, Posted);
            }

            _ = ctx.Set<CustomerSubledgerItem>().Add(item);
            return await ctx.SaveChangesAsync();
        });
    }

    private async Task SeedSupplierAsync(Guid tenant, Guid supplier, DateOnly due, decimal amount, string status = SubledgerStatuses.Open, decimal? openAmount = null, string? currency = null)
    {
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var item = new SupplierSubledgerItem(supplier, Guid.NewGuid(), Posted, due, amount);
            item.AssignTenant(tenant);
            if (currency is not null)
            {
                item.UseCurrency(currency);
            }

            if (openAmount is not null)
            {
                item.Settle(openAmount.Value, status);
            }

            _ = ctx.Set<SupplierSubledgerItem>().Add(item);
            return await ctx.SaveChangesAsync();
        });
    }
}
