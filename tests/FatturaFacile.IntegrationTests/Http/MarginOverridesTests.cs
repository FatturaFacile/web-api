// <copyright file="MarginOverridesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The margin override endpoints: the margin check of a stored document, the approval of a blocked one and the list of approvals.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class MarginOverridesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/pricing/margin-overrides";

    [Fact]
    public async Task Check_JudgesAStoredQuoteAndOrder()
    {
        var world = await factory.SeedCatalogWorldAsync("OverrideCheck");
        var customer = await factory.AddContactAsync(world.Tenant, "Acme");
        var product = await factory.AddProductAsync(world.Tenant, "OVR-" + Guid.NewGuid().ToString("N")[..6], salePrice: 100m);
        var quote = await factory.AddQuoteAsync(world.Tenant, customer, product, unitPrice: 100m, cost: 90m);
        var order = await factory.AddOrderAsync(world.Tenant, customer, product, unitPrice: 100m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync("/api/v1/pricing/margin-policies", new { scope = "GLOBAL", min_margin_percent = 30, requires_approval_role = "sales_manager" });

        using var quoteCheck = await client.GetAtAsync($"{Root}/check/sales_quote/{quote}");
        using var orderCheck = await client.GetAtAsync($"{Root}/check/sales_order/{order}");

        var blocked = (await quoteCheck.ReadJsonAsync()).GetProperty("data");
        var fine = (await orderCheck.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, quoteCheck.StatusCode);
        Assert.Equal(("BLOCKED", "10.00", "30.00", false), (blocked.GetProperty("status").GetString(), blocked.GetProperty("margin_percent").GetString(), blocked.GetProperty("threshold_percent").GetString(), blocked.GetProperty("has_approval").GetBoolean()));
        var line = blocked.GetProperty("lines")[0];
        Assert.Equal(("10.00", "BLOCKED", "90.0000", true, "sales_manager"), (line.GetProperty("margin_percent").GetString(), line.GetProperty("status").GetString(), line.GetProperty("cost").GetString(), line.GetProperty("block_on_violation").GetBoolean(), line.GetProperty("requires_approval_role").GetString()));
        Assert.Equal(("OK", "92.00"), (fine.GetProperty("status").GetString(), fine.GetProperty("margin_percent").GetString()));
    }

    [Fact]
    public async Task Approve_RecordsTheApproval_ListsIt_AndTheCheckSeesIt()
    {
        var world = await factory.SeedCatalogWorldAsync("OverrideApprove");
        var customer = await factory.AddContactAsync(world.Tenant, "Acme");
        var product = await factory.AddProductAsync(world.Tenant, "APR-" + Guid.NewGuid().ToString("N")[..6], salePrice: 100m);
        var quote = await factory.AddQuoteAsync(world.Tenant, customer, product, unitPrice: 100m, cost: 90m);
        var other = await factory.AddQuoteAsync(world.Tenant, customer, product, unitPrice: 100m, cost: 90m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync("/api/v1/pricing/margin-policies", new { scope = "GLOBAL", min_margin_percent = 30 });

        using var approve = await client.PostAsJsonAsync($"{Root}/approve", new { document_type = "sales_quote", document_id = quote, notes = "Key account" });
        using var second = await client.PostAsJsonAsync($"{Root}/approve", new { document_type = "sales_quote", document_id = other });
        using var all = await client.GetAtAsync(Root);
        using var byDocument = await client.GetAtAsync($"{Root}?document_id={quote}");
        using var check = await client.GetAtAsync($"{Root}/check/sales_quote/{quote}");

        var created = (await approve.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, approve.StatusCode);
        Assert.Equal(("sales_quote", quote.ToString(), "10.00", "30.00", "Key account", world.Owner.ToString()), (created.GetProperty("document_type").GetString(), created.GetProperty("document_id").GetString(), created.GetProperty("calculated_margin_percent").GetString(), created.GetProperty("threshold_percent").GetString(), created.GetProperty("notes").GetString(), created.GetProperty("approved_by_user_id").GetString()));
        Assert.Equal(world.Tenant.ToString(), created.GetProperty("tenant_id").GetString());
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(2, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal([created.Id()], (await byDocument.ReadJsonAsync()).Strings("id"));
        Assert.True((await check.ReadJsonAsync()).GetProperty("data").GetProperty("has_approval").GetBoolean());
    }

    [Fact]
    public async Task Approve_OfADocumentThatMeetsItsMargin_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("OverrideNotNeeded");
        var customer = await factory.AddContactAsync(world.Tenant, "Acme");
        var product = await factory.AddProductAsync(world.Tenant, "OK-" + Guid.NewGuid().ToString("N")[..6], salePrice: 100m);
        var order = await factory.AddOrderAsync(world.Tenant, customer, product, unitPrice: 100m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync("/api/v1/pricing/margin-policies", new { scope = "GLOBAL", min_margin_percent = 30 });

        using var response = await client.PostAsJsonAsync($"{Root}/approve", new { document_type = "sales_order", document_id = order });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("document_id"));
    }

    [Fact]
    public async Task Approve_ByARoleThatMayNotAuthorize_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("OverrideForbidden");
        var customer = await factory.AddContactAsync(world.Tenant, "Acme");
        var product = await factory.AddProductAsync(world.Tenant, "FRB-" + Guid.NewGuid().ToString("N")[..6], salePrice: 100m);
        var quote = await factory.AddQuoteAsync(world.Tenant, customer, product, unitPrice: 100m, cost: 90m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await owner.CreateAsync("/api/v1/pricing/margin-policies", new { scope = "GLOBAL", min_margin_percent = 30 });
        using var accountant = await factory.CreateBearerClientAsync(await factory.AddAccountantAsync(world.Tenant, "OverrideAccountant"));

        using var response = await accountant.PostAsJsonAsync($"{Root}/approve", new { document_type = "sales_quote", document_id = quote });
        using var list = await accountant.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Empty((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Approve_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("OverrideInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync($"{Root}/approve", new { });
        using var invalid = await client.PostAsJsonAsync($"{Root}/approve", new { document_type = "invoice", document_id = Guid.CreateVersion7(), notes = new string('n', 2001) });
        using var types = await client.PostAsJsonAsync($"{Root}/approve", new { document_type = 5, document_id = "x", notes = new[] { 1 } });

        foreach (var response in new[] { empty, invalid, types })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        (await empty.ReadJsonAsync()).AssertErrors("document_type", "document_id");
        (await invalid.ReadJsonAsync()).AssertErrors("document_type", "notes");
        (await types.ReadJsonAsync()).AssertErrors("document_type", "document_id", "notes");
    }

    [Fact]
    public async Task UnknownOrForeignDocuments_AreNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("OverrideTenancy");
        var other = await factory.SeedCatalogWorldAsync("OverrideTenancyOther");
        var customer = await factory.AddContactAsync(other.Tenant, "Foreign");
        var product = await factory.AddProductAsync(other.Tenant, "TNT-" + Guid.NewGuid().ToString("N")[..6]);
        var foreign = await factory.AddQuoteAsync(other.Tenant, customer, product, unitPrice: 100m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await client.GetAtAsync($"{Root}/check/sales_quote/{Guid.CreateVersion7()}");
        using var asOrder = await client.GetAtAsync($"{Root}/check/sales_order/{foreign}");
        using var hidden = await client.GetAtAsync($"{Root}/check/sales_quote/{foreign}");
        using var type = await client.GetAtAsync($"{Root}/check/invoice/{foreign}");
        using var approve = await client.PostAsJsonAsync($"{Root}/approve", new { document_type = "sales_quote", document_id = foreign });

        foreach (var response in new[] { unknown, asOrder, hidden, type, approve })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
