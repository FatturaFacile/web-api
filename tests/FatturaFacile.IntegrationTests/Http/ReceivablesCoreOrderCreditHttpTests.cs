// <copyright file="ReceivablesCoreOrderCreditHttpTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ReceivablesCoreOrderCreditHttpTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = SalesOrdersTestSupport.Root;
    private const string SalesPreferences = "/api/v1/settings/preferences/sales";

    [Fact]
    public async Task Confirm_AnOrderOverTheCreditLimitIsPutOnHold()
    {
        var (world, customer) = await SeedAsync("CreditBlock");
        await SeedLimitAsync(world.Tenant, customer, 100m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderAsync(customer);
        var id = order.GetProperty("id").GetString()!;

        using var response = await client.PostAsJsonAsync($"{Root}/{id}/confirm", new { });
        var data = await response.DataAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("on_hold", "on_hold"), (data.GetProperty("status").GetString(), data.GetProperty("credit_status").GetString()));
        var hold = Assert.Single(data.GetProperty("holds").EnumerateArray());
        Assert.False(string.IsNullOrWhiteSpace(hold.GetProperty("reason").GetString()));
        Assert.Equal("active", hold.GetProperty("status").GetString());
        Assert.Equal(hold.GetProperty("id").GetString(), data.GetProperty("credit_hold_id").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("confirmed_at").ValueKind);
    }

    [Fact]
    public async Task Confirm_AnOrderThatIsOnHoldIsRefused()
    {
        var (world, customer) = await SeedAsync("CreditHeld");
        await SeedLimitAsync(world.Tenant, customer, 100m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateOrderAsync(customer)).GetProperty("id").GetString()!;
        using var first = await client.PostAsJsonAsync($"{Root}/{id}/confirm", new { });

        using var second = await client.PostAsJsonAsync($"{Root}/{id}/confirm", new { });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        Assert.True((await second.ReadJsonAsync()).HasError("status"));
    }

    [Fact]
    public async Task Store_AsConfirmedOverTheCreditLimitIsPutOnHold()
    {
        var (world, customer) = await SeedAsync("CreditStore");
        await SeedLimitAsync(world.Tenant, customer, 100m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var order = await client.CreateOrderAsync(customer, status: "confirmed");

        Assert.Equal(("on_hold", "on_hold"), (order.GetProperty("status").GetString(), order.GetProperty("credit_status").GetString()));
        Assert.Equal(1, order.GetProperty("holds").GetArrayLength());
        Assert.NotEqual(JsonValueKind.Null, order.GetProperty("credit_hold_id").ValueKind);
    }

    [Fact]
    public async Task Confirm_InWarnModeConfirmsWithAWarning()
    {
        var (world, customer) = await SeedAsync("CreditWarn");
        await SeedLimitAsync(world.Tenant, customer, 100m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var preferences = await client.PutAsJsonAsync(SalesPreferences, new { credit_check_mode = "warn" });
        var id = (await client.CreateOrderAsync(customer)).GetProperty("id").GetString()!;

        using var response = await client.PostAsJsonAsync($"{Root}/{id}/confirm", new { });
        var data = await response.DataAsync();

        Assert.Equal(HttpStatusCode.OK, preferences.StatusCode);
        Assert.Equal(("confirmed", "warning"), (data.GetProperty("status").GetString(), data.GetProperty("credit_status").GetString()));
        Assert.Equal(0, data.GetProperty("holds").GetArrayLength());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("credit_hold_id").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("confirmed_at").ValueKind);
    }

    [Fact]
    public async Task Confirm_WithTheCheckSwitchedOffIsNotChecked()
    {
        var (world, customer) = await SeedAsync("CreditOff");
        await SeedLimitAsync(world.Tenant, customer, 100m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var preferences = await client.PutAsJsonAsync(SalesPreferences, new { credit_check_mode = "off" });
        var id = (await client.CreateOrderAsync(customer)).GetProperty("id").GetString()!;

        using var response = await client.PostAsJsonAsync($"{Root}/{id}/confirm", new { });
        var data = await response.DataAsync();

        Assert.Equal(HttpStatusCode.OK, preferences.StatusCode);
        Assert.Equal(("confirmed", "not_checked"), (data.GetProperty("status").GetString(), data.GetProperty("credit_status").GetString()));
        Assert.Equal(0, data.GetProperty("holds").GetArrayLength());
    }

    [Fact]
    public async Task Confirm_AnOrderWithinTheCreditLimitIsApproved()
    {
        var (world, customer) = await SeedAsync("CreditWithin");
        await SeedLimitAsync(world.Tenant, customer, 100_000m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateOrderAsync(customer)).GetProperty("id").GetString()!;

        using var response = await client.PostAsJsonAsync($"{Root}/{id}/confirm", new { });
        var data = await response.DataAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("confirmed", "approved"), (data.GetProperty("status").GetString(), data.GetProperty("credit_status").GetString()));
        Assert.Equal(0, data.GetProperty("holds").GetArrayLength());
    }

    [Fact]
    public async Task Confirm_ACustomerWithoutLimitIsApproved()
    {
        var (world, customer) = await SeedAsync("CreditNone");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateOrderAsync(customer)).GetProperty("id").GetString()!;

        using var response = await client.PostAsJsonAsync($"{Root}/{id}/confirm", new { });
        var data = await response.DataAsync();

        Assert.Equal(("confirmed", "approved"), (data.GetProperty("status").GetString(), data.GetProperty("credit_status").GetString()));
    }

    [Fact]
    public async Task Confirm_ACustomerWithAnInvoiceOverdueBeyondTheThresholdIsPutOnHold()
    {
        var (world, customer) = await SeedAsync("CreditOverdue");
        await SeedOverdueInvoiceAsync(world.Tenant, customer);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var preferences = await client.PutAsJsonAsync(SalesPreferences, new { credit_block_overdue_days = 5 });
        var id = (await client.CreateOrderAsync(customer)).GetProperty("id").GetString()!;

        using var response = await client.PostAsJsonAsync($"{Root}/{id}/confirm", new { });
        var data = await response.DataAsync();

        Assert.Equal(HttpStatusCode.OK, preferences.StatusCode);
        Assert.Equal(("on_hold", "on_hold"), (data.GetProperty("status").GetString(), data.GetProperty("credit_status").GetString()));
        var hold = Assert.Single(data.GetProperty("holds").EnumerateArray());
        Assert.Contains("overdue", hold.GetProperty("reason").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Show_ListsTheActiveHoldOfAnOrderOnHold()
    {
        var (world, customer) = await SeedAsync("CreditShow");
        await SeedLimitAsync(world.Tenant, customer, 100m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateOrderAsync(customer, status: "confirmed")).GetProperty("id").GetString()!;

        using var response = await client.GetAtAsync($"{Root}/{id}");
        var data = await response.DataAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("on_hold", data.GetProperty("status").GetString());
        Assert.Equal(1, data.GetProperty("holds").GetArrayLength());
        Assert.Equal(data.GetProperty("holds")[0].GetProperty("id").GetString(), data.GetProperty("credit_hold_id").GetString());
    }

    private async Task<(CatalogWorld World, Guid Customer)> SeedAsync(string label)
    {
        var world = await factory.SeedCatalogWorldAsync(label);
        var customer = await factory.AddContactAsync(world.Tenant, "Acme");
        return (world, customer);
    }

    private Task<Guid> SeedLimitAsync(Guid tenant, Guid customer, decimal granted) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var from = new DateOnly(2020, 1, 1);
            var limit = new CreditLimit(customer, "EUR", granted, from);
            limit.Apply(new CreditLimitTerms("EUR", granted, 0m, InsurerName: null, PolicyNumber: null, 100m, MaxOverdueDays: null, 0m, CreditReactionPolicy.BlockOrder, from, ValidTo: null, IsActive: true, Notes: null));
            limit.AssignTenant(tenant);
            ctx.CreditLimits.Add(limit);
            _ = await ctx.SaveChangesAsync();
            return limit.Id;
        });

    private Task<Guid> SeedOverdueInvoiceAsync(Guid tenant, Guid customer) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = new Invoice(customer, "OVERDUE-" + Guid.NewGuid().ToString("N")[..8], InvoiceTypes.Standard, new DateOnly(2020, 1, 1), "EUR");
            invoice.AssignTenant(tenant);
            invoice.SetTotals(100m, 0m, 100m, 22m, 122m);
            invoice.SetDueDate(new DateOnly(2020, 2, 1));
            invoice.Approve();
            ctx.Invoices.Add(invoice);
            _ = await ctx.SaveChangesAsync();
            return invoice.Id;
        });
}
