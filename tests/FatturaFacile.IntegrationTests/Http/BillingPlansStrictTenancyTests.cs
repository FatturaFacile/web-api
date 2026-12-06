// <copyright file="BillingPlansStrictTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.BillingPlansTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class BillingPlansStrictTenancyTests(ApiFactory factory, TenantContextTests.StrictFactory strict)
    : IClassFixture<ApiFactory>, IClassFixture<TenantContextTests.StrictFactory>
{
    [Fact]
    public async Task MissingRequestContext_IsABadRequest()
    {
        using var client = await strict.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);
        var path = $"{Root}/{Guid.CreateVersion7()}";

        using var index = await client.GetAtAsync(Root);
        using var store = await client.PostAsJsonAsync(Root, new { });
        using var run = await client.PostAsJsonAsync($"{Root}/run", new { });
        using var show = await client.GetAtAsync(path);
        using var cancel = await client.CancelPlanAsync(Guid.CreateVersion7().ToString());

        foreach (var response in new[] { index, store, run, show, cancel })
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal("missing_request_context", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        }
    }

    [Fact]
    public async Task AnotherTenantsPlan_IsHiddenAndNeverChanged()
    {
        var world = await factory.SeedCatalogWorldAsync("BpTenancy");
        var other = await factory.SeedCatalogWorldAsync("BpTenancyOther");
        await factory.UseAccountingCurrencyAsync(world.Tenant, "EUR");
        await factory.UseAccountingCurrencyAsync(other.Tenant, "EUR");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var foreignContact = await factory.AddContactAsync(other.Tenant, "Foreign");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);
        var foreignOrder = await otherClient.CreateOrderWithRatesAsync(foreignContact);
        var own = await client.CreatePlanAsync(order.Id(), Percent("Own", 100m, 10));
        var foreign = await otherClient.CreatePlanAsync(foreignOrder.Id(), Percent("Foreign", 100m, -5));
        var foreignPath = $"{Root}/{foreign.Id()}";

        using var show = await client.GetAtAsync(foreignPath);
        using var cancel = await client.CancelPlanAsync(foreign.Id());
        using var invoice = await client.InvoiceItemAsync(foreign.Id(), foreign.ItemIds()[0]);
        using var mixed = await client.InvoiceItemAsync(own.Id(), foreign.ItemIds()[0]);
        using var run = await client.RunAsync(0);
        using var foreignOrderStore = await client.PostAsJsonAsync(Root, Body(foreignOrder.Id(), Percent("Hijack", 10m, 1)));
        using var filtered = await client.GetAtAsync($"{Root}?sales_order_id={foreignOrder.Id()}");
        using var index = await client.GetAtAsync(Root);
        using var otherIndex = await otherClient.GetAtAsync(Root);
        var untouched = await otherClient.GetPlanAsync(foreign.Id());
        var ownUntouched = await client.GetPlanAsync(own.Id());

        foreach (var response in new[] { show, cancel, invoice, mixed })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.OK, run.StatusCode);
        var result = (await run.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((0, 0), (result.GetProperty("invoices").GetArrayLength(), result.GetProperty("errors").GetArrayLength()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignOrderStore.StatusCode);
        Assert.True((await foreignOrderStore.ReadJsonAsync()).HasError("sales_order_id"));
        Assert.Empty((await filtered.ReadJsonAsync()).Strings("id"));
        Assert.Equal([own.Id()], (await index.ReadJsonAsync()).Strings("id"));
        Assert.Equal([foreign.Id()], (await otherIndex.ReadJsonAsync()).Strings("id"));
        Assert.Equal(("active", "pending", 0m), (untouched.GetProperty("status").GetString(), untouched.GetProperty("items")[0].GetProperty("status").GetString(), untouched.GetProperty("billed_amount").AsDecimal()));
        Assert.Equal(("active", "pending"), (ownUntouched.GetProperty("status").GetString(), ownUntouched.GetProperty("items")[0].GetProperty("status").GetString()));
    }

    [Fact]
    public async Task EachTenantNumbersItsOwnPlans()
    {
        var world = await factory.SeedCatalogWorldAsync("BpNumbers");
        var other = await factory.SeedCatalogWorldAsync("BpNumbersOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var foreignContact = await factory.AddContactAsync(other.Tenant, "Foreign");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);
        var foreignOrder = await otherClient.CreateOrderWithRatesAsync(foreignContact);

        var own = await client.CreatePlanAsync(order.Id(), Percent("Own", 100m, 1));
        var foreign = await otherClient.CreatePlanAsync(foreignOrder.Id(), Percent("Foreign", 100m, 1));

        Assert.Equal(own.GetProperty("schedule_number").GetString(), foreign.GetProperty("schedule_number").GetString());
    }
}
