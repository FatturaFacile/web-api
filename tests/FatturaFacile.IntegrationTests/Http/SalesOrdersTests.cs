// <copyright file="SalesOrdersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SalesOrdersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = SalesOrdersTestSupport.Root;

    [Fact]
    public async Task Store_NumbersTheOrderComputesTheTotalsAndKeepsTheLines()
    {
        var world = await factory.SeedCatalogWorldAsync("Orders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Root, SalesOrdersTestSupport.Body(contact));
        var second = await client.CreateOrderAsync(contact);
        var body = (await created.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);
        Assert.Equal("SO-2026-0001", body.GetProperty("order_number").GetString());
        Assert.Equal("SO-2026-0002", second.GetProperty("order_number").GetString());
        Assert.Equal("draft", body.GetProperty("status").GetString());
        Assert.Equal((100m, 22m, 122m), (body.GetProperty("total_net").AsDecimal(), body.GetProperty("total_tax").AsDecimal(), body.GetProperty("total_gross").AsDecimal()));
        Assert.Equal("2026-04-01", body.GetProperty("due_date").GetString());
        Assert.Equal(("DAP", "Zurich"), (body.GetProperty("incoterm").GetString(), body.GetProperty("incoterm_place").GetString()));
        Assert.Equal("Acme", body.GetProperty("contact").GetProperty("name").GetString());
        Assert.Equal(0, body.GetProperty("holds").GetArrayLength());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("credit_hold_id").ValueKind);
        Assert.False(body.TryGetProperty("items_count", out _));
        var line = Assert.Single(body.GetProperty("items").EnumerateArray());
        Assert.Equal("Widget", line.GetProperty("description").GetString());
        Assert.Equal("2.0000", line.GetProperty("quantity").GetString());
        Assert.Equal("0.0000", line.GetProperty("quantity_delivered").GetString());
        Assert.Equal("100.00", line.GetProperty("line_total").GetString());
    }

    [Fact]
    public async Task Store_AsConfirmedRunsTheConfirmation()
    {
        var world = await factory.SeedCatalogWorldAsync("Orders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var order = await client.CreateOrderAsync(contact, status: "confirmed");

        Assert.Equal("confirmed", order.GetProperty("status").GetString());
        Assert.Equal("approved", order.GetProperty("credit_status").GetString());
        Assert.NotEqual(JsonValueKind.Null, order.GetProperty("confirmed_at").ValueKind);
    }

    [Fact]
    public async Task Show_ReturnsTheOrderWithItsLines()
    {
        var world = await factory.SeedCatalogWorldAsync("Orders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateOrderAsync(contact)).Id();

        using var response = await client.GetAtAsync($"{Root}/{id}");
        var body = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(id, body.Id());
        Assert.Equal("Acme", body.GetProperty("contact").GetProperty("name").GetString());
        Assert.Single(body.GetProperty("items").EnumerateArray());
    }

    [Fact]
    public async Task Show_AndMutations_OfAnUnknownOrderAreNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("Orders");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{Root}/{Guid.CreateVersion7()}";

        using var show = await client.GetAtAsync(path);
        using var patch = await client.PatchAsJsonAsync(path, new { notes = "x" });
        using var delete = await client.DeleteAtAsync(path);
        using var confirm = await client.PostAsJsonAsync(path + "/confirm", new { });
        using var cancel = await client.PostAsJsonAsync(path + "/cancel", new { reason = "x" });

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, patch.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, confirm.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, cancel.StatusCode);
    }

    [Fact]
    public async Task Store_WithInvalidFields_ReportsEveryError()
    {
        var world = await factory.SeedCatalogWorldAsync("Orders");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var typed = await client.PostAsJsonAsync(Root, new { contact_id = "x", date = "nope", currency = 5, items = "x" });
        using var unknownContact = await client.PostAsJsonAsync(Root, SalesOrdersTestSupport.Body(Guid.CreateVersion7()));
        var emptyBody = await empty.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        foreach (var field in new[] { "contact_id", "date", "currency", "items" })
        {
            Assert.True(emptyBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownContact.StatusCode);
        Assert.True((await unknownContact.ReadJsonAsync()).HasError("contact_id"));
    }

    [Fact]
    public async Task Store_WithInvalidIncotermStatusAndDueDate_IsRejected()
    {
        var world = await factory.SeedCatalogWorldAsync("Orders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new
        {
            contact_id = contact,
            date = "2026-03-01",
            currency = "EUR",
            due_date = "2026-02-01",
            incoterm = "XYZ",
            status = "approved",
            items = new[] { new { description = string.Empty, quantity = 0, unit_price = -1, tax_rate = 101 } },
        };

        using var response = await client.PostAsJsonAsync(Root, body);
        var json = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var field in new[] { "due_date", "incoterm", "status", "items.0.description", "items.0.quantity", "items.0.unit_price", "items.0.tax_rate" })
        {
            Assert.True(json.HasError(field), field);
        }
    }

    [Fact]
    public async Task Update_PatchesFieldsAndPutReplacesTheLines()
    {
        var world = await factory.SeedCatalogWorldAsync("Orders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateOrderAsync(contact)).Id();

        var patched = await client.PatchOrderAsync(id, new { notes = "Changed", due_date = "2026-12-31", incoterm = (string?)null });
        using var put = await client.PutAsJsonAsync($"{Root}/{id}", new { items = new[] { new { description = "Only", quantity = 1, unit_price = 10, tax_rate = 0 } } });
        var replaced = (await put.ReadJsonAsync()).GetProperty("data");

        Assert.Equal("Changed", patched.GetProperty("notes").GetString());
        Assert.Equal("2026-12-31", patched.GetProperty("due_date").GetString());
        Assert.Equal(JsonValueKind.Null, patched.GetProperty("incoterm").ValueKind);
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal("Only", Assert.Single(replaced.GetProperty("items").EnumerateArray()).GetProperty("description").GetString());
        Assert.Equal(10m, replaced.GetProperty("total_net").AsDecimal());
    }

    [Fact]
    public async Task Update_FollowsTheStatusMachine()
    {
        var world = await factory.SeedCatalogWorldAsync("Orders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateOrderAsync(contact)).Id();
        _ = await client.PatchOrderAsync(id, new { status = "shipped" });

        using var invalid = await client.PatchAsJsonAsync($"{Root}/{id}", new { status = "confirmed" });
        using var lines = await client.PatchAsJsonAsync($"{Root}/{id}", new { items = new[] { new { description = "x", quantity = 1, unit_price = 1, tax_rate = 0 } } });
        var completed = await client.PatchOrderAsync(id, new { status = "completed" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True((await invalid.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lines.StatusCode);
        Assert.True((await lines.ReadJsonAsync()).HasError("items"));
        Assert.Equal("completed", completed.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Update_ToConfirmedAndToCancelledRunTheFulfillmentRules()
    {
        var world = await factory.SeedCatalogWorldAsync("Orders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateOrderAsync(contact)).Id();

        var confirmed = await client.PatchOrderAsync(id, new { status = "confirmed" });
        var cancelled = await client.PatchOrderAsync(id, new { status = "cancelled" });

        Assert.Equal("confirmed", confirmed.GetProperty("status").GetString());
        Assert.Equal("cancelled", cancelled.GetProperty("status").GetString());
        Assert.Equal("released", cancelled.GetProperty("inventory_status").GetString());
        Assert.Contains("Cancellation reason: cancelled from the sales API", cancelled.GetProperty("notes").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Destroy_RemovesTheOrder()
    {
        var world = await factory.SeedCatalogWorldAsync("Orders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateOrderAsync(contact)).Id();

        using var deleted = await client.DeleteAtAsync($"{Root}/{id}");
        using var show = await client.GetAtAsync($"{Root}/{id}");
        using var again = await client.DeleteAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }

    [Fact]
    public async Task Destroy_OfAnOrderWithDeliveredQuantitiesIsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("OrdersMoved");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateOrderAsync(contact)).Id();
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var item = await ctx.SalesOrderItems.IgnoreQueryFilters().SingleAsync(i => i.SalesOrderId == Guid.Parse(id));
            item.SetFulfillment(1m, 0m, 0m);
            return await ctx.SaveChangesAsync();
        });

        using var delete = await client.DeleteAtAsync($"{Root}/{id}");
        using var lines = await client.PatchAsJsonAsync($"{Root}/{id}", new { items = new[] { new { description = "x", quantity = 1, unit_price = 1, tax_rate = 0 } } });
        using var show = await client.GetAtAsync($"{Root}/{id}");
        var line = (await show.ReadJsonAsync()).GetProperty("data").GetProperty("items")[0];

        Assert.Equal(HttpStatusCode.UnprocessableEntity, delete.StatusCode);
        Assert.True((await delete.ReadJsonAsync()).HasError("order"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lines.StatusCode);
        Assert.True((await lines.ReadJsonAsync()).HasError("items"));
        Assert.Equal("1.0000", line.GetProperty("quantity_delivered").GetString());
    }

    [Fact]
    public async Task Index_SupportsStatusFilterSortingAndPagination()
    {
        var world = await factory.SeedCatalogWorldAsync("Orders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await client.CreateOrderAsync(contact, "2026-01-10");
        _ = await client.CreateOrderAsync(contact, "2026-02-10");
        _ = await client.CreateOrderAsync(contact, "2026-03-10");
        _ = await client.PatchOrderAsync(first.Id(), new { status = "confirmed" });

        using var all = await client.GetAtAsync(Root);
        using var confirmed = await client.GetAtAsync(Root + "?status=confirmed");
        using var blankStatus = await client.GetAtAsync(Root + "?status=%20");
        using var ascending = await client.GetAtAsync(Root + "?sort_by=date&sort_dir=asc");
        using var page = await client.GetAtAsync(Root + "?sort_by=date&sort_dir=asc&per_page=2&page=2");
        using var filter = await client.GetAtAsync(Root + "?filter[status][]=draft&sort_by=date");
        using var values = await client.GetAtAsync(Root + "?grid_values=status");
        var allBody = await all.ReadJsonAsync();
        var pageBody = await page.ReadJsonAsync();

        Assert.Equal(["2026-03-10", "2026-02-10", "2026-01-10"], allBody.Strings("date"));
        Assert.Equal("Acme", allBody.GetProperty("data")[0].GetProperty("contact").GetProperty("name").GetString());
        Assert.Equal(1, allBody.GetProperty("data")[0].GetProperty("items_count").GetInt32());
        Assert.False(allBody.GetProperty("data")[0].TryGetProperty("items", out _));
        Assert.Equal(["SO-2026-0001"], (await confirmed.ReadJsonAsync()).Strings("order_number"));
        Assert.Equal(3, (await blankStatus.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(["2026-01-10", "2026-02-10", "2026-03-10"], (await ascending.ReadJsonAsync()).Strings("date"));
        Assert.Equal(["2026-03-10"], pageBody.Strings("date"));
        Assert.Equal((2, 3, 2), (pageBody.GetProperty("meta").GetProperty("current_page").GetInt32(), pageBody.GetProperty("meta").GetProperty("total").GetInt32(), pageBody.GetProperty("meta").GetProperty("last_page").GetInt32()));
        Assert.Equal(2, (await filter.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal("status", (await values.ReadJsonAsync()).GetProperty("meta").GetProperty("column").GetString());
    }

    [Fact]
    public async Task Confirm_ConfirmsTheOrderAndIsRepeatable()
    {
        var world = await factory.SeedCatalogWorldAsync("Orders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateOrderAsync(contact)).Id();

        using var first = await client.PostAsJsonAsync($"{Root}/{id}/confirm", new { });
        using var second = await client.PostAsJsonAsync($"{Root}/{id}/confirm", new { });
        var body = (await first.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal("confirmed", body.GetProperty("status").GetString());
        Assert.Equal("approved", body.GetProperty("credit_status").GetString());
        Assert.Single(body.GetProperty("items").EnumerateArray());
    }

    [Fact]
    public async Task Confirm_RefusesAnOrderThatCannotBeConfirmed()
    {
        var world = await factory.SeedCatalogWorldAsync("Orders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var cancelled = (await client.CreateOrderAsync(contact)).Id();
        var onHold = (await client.CreateOrderAsync(contact)).Id();
        _ = await client.PatchOrderAsync(cancelled, new { status = "cancelled" });
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var order = await ctx.SalesOrders.IgnoreQueryFilters().SingleAsync(o => o.Id == Guid.Parse(onHold));
            order.ChangeStatus("on_hold");
            return await ctx.SaveChangesAsync();
        });

        using var cancelledResponse = await client.PostAsJsonAsync($"{Root}/{cancelled}/confirm", new { });
        using var holdResponse = await client.PostAsJsonAsync($"{Root}/{onHold}/confirm", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelledResponse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, holdResponse.StatusCode);
        Assert.True((await holdResponse.ReadJsonAsync()).HasError("status"));
    }

    [Fact]
    public async Task Cancel_CancelsTheOrderAndKeepsTheReason()
    {
        var world = await factory.SeedCatalogWorldAsync("Orders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateOrderAsync(contact, status: "confirmed")).Id();

        using var missing = await client.PostAsJsonAsync($"{Root}/{id}/cancel", new { });
        using var tooLong = await client.PostAsJsonAsync($"{Root}/{id}/cancel", new { reason = new string('r', 501) });
        using var cancelled = await client.PostAsJsonAsync($"{Root}/{id}/cancel", new { reason = "customer left" });
        var body = (await cancelled.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("reason"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal("cancelled", body.GetProperty("status").GetString());
        Assert.Contains("Cancellation reason: customer left", body.GetProperty("notes").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Cancel_RefusesAnOrderThatShipped()
    {
        var world = await factory.SeedCatalogWorldAsync("Orders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateOrderAsync(contact)).Id();
        _ = await client.PatchOrderAsync(id, new { status = "shipped" });

        using var response = await client.PostAsJsonAsync($"{Root}/{id}/cancel", new { reason = "late" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("status"));
    }
}
