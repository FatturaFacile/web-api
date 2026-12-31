// <copyright file="SalesOrdersWorkspaceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.CreditManagementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SalesOrdersWorkspaceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = SalesOrdersWorkspaceTestSupport.Root;

    [Fact]
    public async Task AtpCheck_ReportsEveryLineAsPromisableToday()
    {
        var world = await factory.SeedCatalogWorldAsync("WsAtp");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var product = await factory.AddReferencedProductAsync();
        var other = await factory.AddReferencedProductAsync();
        var body = new
        {
            lines = new object[]
            {
                new { product_id = product, quantity = 2.5m, requested_date = "2030-01-31" },
                new { product_id = other, quantity = "1", warehouse_id = (Guid?)null },
            },
            warehouse_id = warehouse,
        };

        using var response = await client.PostAsJsonAsync($"{Root}/atp-check", body);
        var data = (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, data.Count);
        Assert.Equal((product.ToString(), warehouse.ToString(), "available_on_time", "full_immediate"), (data[0].GetProperty("product_id").GetString(), data[0].GetProperty("warehouse_id").GetString(), data[0].GetProperty("atp_status").GetString(), data[0].GetProperty("fulfillment_suggestion").GetString()));
        Assert.Equal((2.5m, 2.5m, 0m), (data[0].GetProperty("requested_quantity").AsDecimal(), data[0].GetProperty("available_now_qty").AsDecimal(), data[0].GetProperty("shortage_qty").AsDecimal()));
        Assert.All(data, row => Assert.False(row.GetProperty("stock_relevant").GetBoolean()));
        Assert.All(data, row => Assert.Equal(DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), row.GetProperty("earliest_atp_date").GetString()));
        Assert.All(data, row => Assert.Equal(System.Text.Json.JsonValueKind.Null, row.GetProperty("ctp_estimated_date").ValueKind));
    }

    [Fact]
    public async Task AtpCheck_LineWarehouseWinsOverTheRequestWarehouse()
    {
        var world = await factory.SeedCatalogWorldAsync("WsAtpWarehouse");
        var first = await factory.AddWarehouseAsync(world.Tenant, "First");
        var second = await factory.AddWarehouseAsync(world.Tenant, "Second");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync($"{Root}/atp-check", new { lines = new[] { new { product_id = await factory.AddReferencedProductAsync(), quantity = 1, warehouse_id = second } }, warehouse_id = first });
        var row = (await response.ReadJsonAsync()).GetProperty("data")[0];

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(second.ToString(), row.GetProperty("warehouse_id").GetString());
    }

    [Fact]
    public async Task AtpCheck_InvalidPayloads_AreRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("WsAtpInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{Root}/atp-check";

        using var empty = await client.PostAsJsonAsync(path, new { });
        using var noBody = await client.PostAsync(new Uri(path, UriKind.Relative), content: null);
        using var noLines = await client.PostAsJsonAsync(path, new { lines = Array.Empty<object>() });
        using var tooMany = await client.PostAsJsonAsync(path, new { lines = Enumerable.Range(0, 201).Select(_ => new { product_id = Guid.CreateVersion7(), quantity = 1 }) });
        using var notArray = await client.PostAsJsonAsync(path, new { lines = "x" });
        using var badLine = await client.PostAsJsonAsync(path, new { lines = new object[] { new { quantity = 0 }, new { product_id = "x", quantity = "abc", requested_date = "nope", warehouse_id = 5 }, new { product_id = Guid.CreateVersion7(), quantity = -1, warehouse_id = Guid.CreateVersion7() } } });
        using var badWarehouse = await client.PostAsJsonAsync(path, new { lines = new[] { new { product_id = Guid.CreateVersion7(), quantity = 1 } }, warehouse_id = Guid.CreateVersion7() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("lines"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBody.StatusCode);
        Assert.True((await noBody.ReadJsonAsync()).HasError("lines"));
        Assert.True((await noLines.ReadJsonAsync()).HasError("lines"));
        Assert.True((await tooMany.ReadJsonAsync()).HasError("lines"));
        Assert.True((await notArray.ReadJsonAsync()).HasError("lines"));
        var bad = await badLine.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLine.StatusCode);
        Assert.True(bad.HasError("lines.0.product_id"));
        Assert.True(bad.HasError("lines.0.quantity"));
        Assert.True(bad.HasError("lines.1.product_id"));
        Assert.True(bad.HasError("lines.1.quantity"));
        Assert.True(bad.HasError("lines.1.requested_date"));
        Assert.True(bad.HasError("lines.1.warehouse_id"));
        Assert.True(bad.HasError("lines.2.quantity"));
        Assert.True(bad.HasError("lines.2.warehouse_id"));
        Assert.True((await badWarehouse.ReadJsonAsync()).HasError("warehouse_id"));
    }

    [Fact]
    public async Task Backorders_ListsTheOpenLinesAndFiltersThem()
    {
        var world = await factory.SeedCatalogWorldAsync("WsBackorders");
        var acme = await factory.AddContactAsync(world.Tenant, "Acme");
        var other = await factory.AddContactAsync(world.Tenant, "Other");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(acme, 4m, 2m);
        _ = await client.CreateConfirmedOrderAsync(other, 1m);

        using var all = await client.GetAtAsync($"{Root}/backorders");
        using var byContact = await client.GetAtAsync($"{Root}/backorders?contact_id={acme}");
        using var byProduct = await client.GetAtAsync($"{Root}/backorders?product_id={await factory.AddReferencedProductAsync()}");
        using var invalid = await client.GetAtAsync($"{Root}/backorders?per_page=1");
        var allBody = await all.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(3, allBody.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(2, (await byContact.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await byProduct.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Contains(allBody.GetProperty("data").EnumerateArray(), r => string.Equals(r.GetProperty("order_number").GetString(), order.GetProperty("order_number").GetString(), StringComparison.Ordinal));
    }

    [Fact]
    public async Task CreateDdt_ShipsTheOrderInFullOrInPart()
    {
        var world = await factory.SeedCatalogWorldAsync("WsDdt");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 4m, 2m);
        var first = order.GetProperty("items")[0].Id();

        using var partial = await client.PostAsJsonAsync($"{Root}/{order.Id()}/create-ddt", new { lines = new Dictionary<string, decimal> { [first] = 1m }, residual_mode = "backorder", carrier_name = "DHL", notes = "Partial" });
        using var rest = await client.PostAsJsonAsync($"{Root}/{order.Id()}/create-ddt", new { residual_mode = "keep_open" });
        var partialNote = (await partial.ReadJsonAsync()).GetProperty("data");
        var after = await client.GetOrderAsync(order.Id());

        Assert.Equal(HttpStatusCode.Created, partial.StatusCode);
        Assert.Equal(order.Id(), partialNote.GetProperty("sales_order_id").GetString());
        Assert.Equal("DHL", partialNote.GetProperty("carrier_name").GetString());
        Assert.Equal(HttpStatusCode.Created, rest.StatusCode);
        Assert.Equal(6m, after.GetProperty("items").EnumerateArray().Sum(i => i.GetProperty("quantity_delivered").AsDecimal()));
    }

    [Fact]
    public async Task CreateDdt_WithoutABodyShipsEverything_AndCancelResidualIsAccepted()
    {
        var world = await factory.SeedCatalogWorldAsync("WsDdtEmpty");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var one = await client.CreateConfirmedOrderAsync(contact, 3m);
        var two = await client.CreateConfirmedOrderAsync(contact, 3m);

        using var empty = await client.PostAsync(new Uri($"{Root}/{one.Id()}/create-ddt", UriKind.Relative), content: null);
        using var cancelResidual = await client.PostAsJsonAsync($"{Root}/{two.Id()}/create-ddt", new { residual_mode = "cancel_residual" });

        Assert.Equal(HttpStatusCode.Created, empty.StatusCode);
        Assert.Equal(HttpStatusCode.Created, cancelResidual.StatusCode);
    }

    [Fact]
    public async Task CreateDdt_InvalidInput_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("WsDdtInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 3m);
        var path = $"{Root}/{order.Id()}/create-ddt";

        using var residual = await client.PostAsJsonAsync(path, new { residual_mode = "split" });
        using var residualType = await client.PostAsJsonAsync(path, new { residual_mode = 5 });
        using var both = await client.PostAsJsonAsync(path, new { residual_mode = "split", packages_count = "many" });
        using var zero = await client.PostAsJsonAsync(path, new { lines = new Dictionary<string, decimal> { [order.GetProperty("items")[0].Id()] = 0m } });
        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.CreateVersion7()}/create-ddt", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, residual.StatusCode);
        Assert.True((await residual.ReadJsonAsync()).HasError("residual_mode"));
        Assert.True((await residualType.ReadJsonAsync()).HasError("residual_mode"));
        var bothBody = await both.ReadJsonAsync();
        Assert.True(bothBody.HasError("residual_mode"));
        Assert.True(bothBody.HasError("packages_count"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, zero.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task CreditRelease_ReleasesTheCreditHoldsAndConfirmsTheOrder()
    {
        var world = await factory.SeedCatalogWorldAsync("WsRelease");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var orderId = await factory.SeedBlockedOrderAsync(client, world.Tenant, contact, activeHolds: 2);

        using var release = await client.PostAsJsonAsync($"{Root}/{orderId}/credit-release", new { notes = "Paid in advance" });
        using var again = await client.PostAsJsonAsync($"{Root}/{orderId}/credit-release", new { notes = "Paid in advance" });
        var order = (await release.ReadJsonAsync()).GetProperty("data");
        var stored = await client.GetOrderAsync(orderId.ToString());

        Assert.Equal(HttpStatusCode.OK, release.StatusCode);
        Assert.Equal(("confirmed", "approved"), (order.GetProperty("status").GetString(), order.GetProperty("credit_status").GetString()));
        Assert.Equal("confirmed", stored.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.True((await again.ReadJsonAsync()).HasError("status"));
    }

    [Fact]
    public async Task CreditRelease_OfAnOrderNotBlockedByCredit_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("WsReleaseOpen");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await client.CreateOrderAsync(contact);
        var onHoldWithoutHold = await factory.SeedBlockedOrderAsync(client, world.Tenant, contact, activeHolds: 0);

        using var notBlocked = await client.PostAsJsonAsync($"{Root}/{draft.Id()}/credit-release", new { notes = "Approved" });
        using var noHold = await client.PostAsJsonAsync($"{Root}/{onHoldWithoutHold}/credit-release", new { notes = "Approved" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notBlocked.StatusCode);
        Assert.True((await notBlocked.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noHold.StatusCode);
    }

    [Fact]
    public async Task CreditRelease_InvalidNotes_AreRefused_AndAnUnknownOrderIsNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("WsReleaseInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var orderId = await factory.SeedBlockedOrderAsync(client, world.Tenant, contact);
        var path = $"{Root}/{orderId}/credit-release";

        using var missing = await client.PostAsJsonAsync(path, new { });
        using var noBody = await client.PostAsync(new Uri(path, UriKind.Relative), content: null);
        using var tooShort = await client.PostAsJsonAsync(path, new { notes = "abcd" });
        using var tooLong = await client.PostAsJsonAsync(path, new { notes = new string('n', 2001) });
        using var notText = await client.PostAsJsonAsync(path, new { notes = 12345 });
        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.CreateVersion7()}/credit-release", new { notes = "Approved" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("notes"));
        Assert.True((await noBody.ReadJsonAsync()).HasError("notes"));
        Assert.True((await tooShort.ReadJsonAsync()).HasError("notes"));
        Assert.True((await tooLong.ReadJsonAsync()).HasError("notes"));
        Assert.True((await notText.ReadJsonAsync()).HasError("notes"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task CreditRelease_RequiresACreditManager()
    {
        var world = await factory.SeedCatalogWorldAsync("WsReleaseRole");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var orderId = await factory.SeedBlockedOrderAsync(owner, world.Tenant, contact);
        using var sales = await factory.CreateBearerClientAsync(await factory.AddUserWithRoleAsync(world.Tenant, "ws", SalesRole));
        using var manager = await factory.CreateBearerClientAsync(await factory.AddUserWithRoleAsync(world.Tenant, "ws", SalesManagerRole));

        using var refused = await sales.PostAsJsonAsync($"{Root}/{orderId}/credit-release", new { notes = "Approved" });
        using var granted = await manager.PostAsJsonAsync($"{Root}/{orderId}/credit-release", new { notes = "Approved" });

        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        Assert.Equal(HttpStatusCode.OK, granted.StatusCode);
    }

    [Fact]
    public async Task GenerateReplenishment_ReturnsTheOrderWithNothingCreated()
    {
        var world = await factory.SeedCatalogWorldAsync("WsReplenish");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 2m);

        using var response = await client.PostAsJsonAsync($"{Root}/{order.Id()}/generate-replenishment", new { });
        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.CreateVersion7()}/generate-replenishment", new { });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal((order.Id(), "confirmed"), (data.Id(), data.GetProperty("status").GetString()));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task ReevaluateAtp_ReturnsTheOrderUnchanged()
    {
        var world = await factory.SeedCatalogWorldAsync("WsReevaluate");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 2m);

        using var response = await client.PostAsJsonAsync($"{Root}/{order.Id()}/reevaluate-atp", new { });
        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.CreateVersion7()}/reevaluate-atp", new { });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal((order.Id(), "confirmed"), (data.Id(), data.GetProperty("status").GetString()));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task ActionsOfAnotherTenant_AreNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("WsTenant");
        var other = await factory.SeedCatalogWorldAsync("WsTenantOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var order = await owner.CreateConfirmedOrderAsync(contact, 2m);
        var blocked = await factory.SeedBlockedOrderAsync(owner, world.Tenant, contact);

        using var ddt = await intruder.PostAsJsonAsync($"{Root}/{order.Id()}/create-ddt", new { });
        using var release = await intruder.PostAsJsonAsync($"{Root}/{blocked}/credit-release", new { notes = "Approved" });
        using var replenish = await intruder.PostAsJsonAsync($"{Root}/{order.Id()}/generate-replenishment", new { });
        using var reevaluate = await intruder.PostAsJsonAsync($"{Root}/{order.Id()}/reevaluate-atp", new { });
        using var backorders = await intruder.GetAtAsync($"{Root}/backorders");

        Assert.Equal(HttpStatusCode.NotFound, ddt.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, release.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, replenish.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, reevaluate.StatusCode);
        Assert.Equal(0, (await backorders.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }
}
