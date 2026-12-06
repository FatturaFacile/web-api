// <copyright file="ProcurementPurchaseOrdersAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementAgreementsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementPurchaseOrdersAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Anonymous_RequestsAreRejectedWith401()
    {
        var id = Guid.NewGuid();
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var responses = await SendAllAsync(anonymous, id);

        Assert.All(responses, status => Assert.Equal(HttpStatusCode.Unauthorized, status));
    }

    [Fact]
    public async Task DeniedUser_IsRejectedWith403OnEveryEndpoint()
    {
        var world = await factory.SeedProcurementWorldAsync("PoDenied");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var responses = await SendAllAsync(denied, order);

        Assert.All(responses, status => Assert.Equal(HttpStatusCode.Forbidden, status));
        Assert.Equal("draft", (await factory.OrderStateAsync(order)).Status);
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedProcurementWorldAsync("PoReader");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var list = await reader.GetAtAsync(OrdersRoot);
        using var show = await reader.GetAtAsync($"{OrdersRoot}/{order}");
        using var overdue = await reader.GetAtAsync($"{OrdersRoot}/overdue");
        var writes = await SendWritesAsync(reader, order, supplier);

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(HttpStatusCode.OK, overdue.StatusCode);
        Assert.All(writes, status => Assert.Equal(HttpStatusCode.Forbidden, status));
        Assert.Equal(("draft", true), ((await factory.OrderStateAsync(order)).Status, await factory.OrderExistsAsync(order)));
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        using var create = await client.PostAsJsonAsync(OrdersRoot, new { });
        using var preview = await client.PostAsJsonAsync($"{OrdersRoot}/pricing-preview", new { });
        using var update = await client.PutAsJsonAsync($"{OrdersRoot}/{id}", new { });
        using var patch = await client.PatchAsJsonAsync($"{OrdersRoot}/{id}", new { });
        using var delete = await client.DeleteAsync($"{OrdersRoot}/{id}");
        using var submit = await client.PostAsJsonAsync($"{OrdersRoot}/{id}/submit-approval", new { });
        using var approve = await client.PostAsJsonAsync($"{OrdersRoot}/{id}/approve", new { });
        using var reject = await client.PostAsJsonAsync($"{OrdersRoot}/{id}/reject", new { });
        using var cancel = await client.PostAsJsonAsync($"{OrdersRoot}/{id}/cancel", new { });
        using var send = await client.PostAsJsonAsync($"{OrdersRoot}/{id}/send", new { });

        Assert.All([create, preview, update, patch, delete, submit, approve, reject, cancel, send], response => Assert.Equal(419, (int)response.StatusCode));
    }

    [Fact]
    public async Task OrdersOfAnotherTenant_AreInvisibleAndUntouchable()
    {
        var world = await factory.SeedProcurementWorldAsync("PoTenancy");
        var foreignWorld = await factory.SeedProcurementWorldAsync("PoForeign");
        var foreignSupplier = await factory.AddSupplierAsync(foreignWorld.Tenant, "FOR-1");
        var foreignOrder = await factory.AddProcurementOrderAsync(foreignWorld.Tenant, foreignSupplier, PurchaseOrderStatus.Sent, expectedOffset: -5);
        var foreignDraft = await factory.AddProcurementOrderAsync(foreignWorld.Tenant, foreignSupplier);
        var foreignPending = await factory.AddProcurementOrderAsync(foreignWorld.Tenant, foreignSupplier, PurchaseOrderStatus.PendingApproval);
        var ownSupplier = await factory.AddSupplierAsync(world.Tenant, "OWN-1");
        var own = await factory.AddProcurementOrderAsync(world.Tenant, ownSupplier);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var show = await http.GetAtAsync($"{OrdersRoot}/{foreignDraft}");
        using var put = await http.PutAsJsonAsync($"{OrdersRoot}/{foreignDraft}", new { notes = "X" });
        using var patch = await http.PatchAsJsonAsync($"{OrdersRoot}/{foreignDraft}", new { notes = "X" });
        using var delete = await http.DeleteAsync($"{OrdersRoot}/{foreignDraft}");
        using var submit = await http.PostAsJsonAsync($"{OrdersRoot}/{foreignDraft}/submit-approval", new { });
        using var approve = await http.PostAsJsonAsync($"{OrdersRoot}/{foreignPending}/approve", new { });
        using var reject = await http.PostAsJsonAsync($"{OrdersRoot}/{foreignPending}/reject", new { });
        using var cancel = await http.PostAsJsonAsync($"{OrdersRoot}/{foreignDraft}/cancel", new { });
        using var send = await http.PostAsJsonAsync($"{OrdersRoot}/{foreignDraft}/send", new { });
        var list = await http.ReadDataAsync(OrdersRoot);
        var overdue = await http.ReadDataAsync($"{OrdersRoot}/overdue");

        Assert.All([show, put, patch, delete, submit, approve, reject, cancel, send], response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
        Assert.Equal([own.ToString()], list.EnumerateArray().Select(o => o.Id()));
        Assert.Equal(0, overdue.GetArrayLength());
        Assert.Equal(("draft", true), ((await factory.OrderStateAsync(foreignDraft)).Status, await factory.OrderExistsAsync(foreignDraft)));
        Assert.Equal("pending_approval", (await factory.OrderStateAsync(foreignPending)).Status);
        Assert.Equal("sent", (await factory.OrderStateAsync(foreignOrder)).Status);
    }

    [Fact]
    public async Task ForeignSuppliersAgreementsAndCatalogueEntries_CannotBeUsedOnAnOrder()
    {
        var world = await factory.SeedProcurementWorldAsync("PoForeignRefs");
        var foreignWorld = await factory.SeedProcurementWorldAsync("PoForeignRefsOther");
        var foreignSupplier = await factory.AddSupplierAsync(foreignWorld.Tenant, "FOR-1");
        var foreignContract = await factory.AddContractAsync(foreignWorld.Tenant, foreignSupplier, configure: c => c.ChangeStatus("active"));
        var foreignCatalog = await factory.AddCatalogAsync(foreignWorld.Tenant, foreignSupplier);
        var ownSupplier = await factory.AddSupplierAsync(world.Tenant, "OWN-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var supplier = await http.PostAsJsonAsync(OrdersRoot, ValidOrderBody(foreignSupplier));
        using var contract = await http.PostAsJsonAsync(OrdersRoot, new { supplier_id = ownSupplier, supplier_contract_id = foreignContract, order_date = DateText(0), expected_delivery_date = DateText(1), lines = new[] { new { quantity_ordered = 1, unit_price = 1 } } });
        using var catalog = await http.PostAsJsonAsync(OrdersRoot, new { supplier_id = ownSupplier, order_date = DateText(0), expected_delivery_date = DateText(1), lines = new[] { new { supplier_catalog_id = foreignCatalog, quantity_ordered = 1, unit_price = 1 } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, supplier.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, contract.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, catalog.StatusCode);
        Assert.Equal(["supplier_id"], await supplier.ErrorKeysAsync());
        Assert.Equal(["supplier_contract_id"], await contract.ErrorKeysAsync());
        Assert.Equal(["lines.0.supplier_catalog_id"], await catalog.ErrorKeysAsync());
    }

    private static async Task<HttpStatusCode[]> SendAllAsync(HttpClient client, Guid id)
    {
        var reads = new[]
        {
            await client.GetAtAsync(OrdersRoot),
            await client.GetAtAsync($"{OrdersRoot}/overdue"),
            await client.GetAtAsync($"{OrdersRoot}/{id}"),
        };
        var writes = await SendWritesAsync(client, id, Guid.NewGuid());
        var statuses = reads.Select(response => response.StatusCode).Concat(writes).ToArray();
        foreach (var response in reads)
        {
            response.Dispose();
        }

        return statuses;
    }

    private static async Task<HttpStatusCode[]> SendWritesAsync(HttpClient client, Guid id, Guid supplier)
    {
        var responses = new[]
        {
            await client.PostAsJsonAsync(OrdersRoot, ValidOrderBody(supplier)),
            await client.PostAsJsonAsync($"{OrdersRoot}/pricing-preview", new { quantity = 1, unit_price = 1 }),
            await client.PutAsJsonAsync($"{OrdersRoot}/{id}", new { notes = "X" }),
            await client.PatchAsJsonAsync($"{OrdersRoot}/{id}", new { notes = "X" }),
            await client.DeleteAsync($"{OrdersRoot}/{id}"),
            await client.PostAsJsonAsync($"{OrdersRoot}/{id}/submit-approval", new { }),
            await client.PostAsJsonAsync($"{OrdersRoot}/{id}/approve", new { }),
            await client.PostAsJsonAsync($"{OrdersRoot}/{id}/reject", new { }),
            await client.PostAsJsonAsync($"{OrdersRoot}/{id}/cancel", new { }),
            await client.PostAsJsonAsync($"{OrdersRoot}/{id}/send", new { }),
        };
        var statuses = responses.Select(response => response.StatusCode).ToArray();
        foreach (var response in responses)
        {
            response.Dispose();
        }

        return statuses;
    }
}
