// <copyright file="InventoryPortalRequestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryPortalRequestTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/portal-requests";

    [Fact]
    public async Task List_ShowsTheRequestsOldestFirst_FiltersByStatusAndPages()
    {
        var world = await factory.SeedInventoryWorldAsync("Portal");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var contact = await factory.AddContactAsync(world.Tenant, "Customer SA");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await factory.AddPortalRequestAsync(world.Tenant, contact, stock.Warehouse, stock.ItemA, ("withdrawal", 10m));
        var second = await factory.AddPortalRequestAsync(world.Tenant, contact, stock.Warehouse, stock.ItemA, ("return", 5m), stock.Lot);
        using var rejected = await owner.PostAsJsonAsync($"{Root}/{second}/reject", new { decision_note = "No room" });
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);

        using var all = await owner.GetAtAsync(Root);
        using var pending = await owner.GetAtAsync($"{Root}?status=pending");
        using var decided = await owner.GetAtAsync($"{Root}?status=rejected");
        using var unknown = await owner.GetAtAsync($"{Root}?status=lost");
        using var paged = await owner.GetAtAsync($"{Root}?per_page=1");

        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(new[] { first.ToString(), second.ToString() }, rows.Select(r => r.GetProperty("id").GetString()!).ToArray());
        Assert.Equal("withdrawal", rows[0].GetProperty("request_type").GetString());
        Assert.Equal(10m, rows[0].GetProperty("quantity").GetDecimal());
        Assert.Equal("pending", rows[0].GetProperty("status").GetString());
        Assert.Equal(contact.ToString(), rows[0].GetProperty("contact_id").GetString());
        Assert.Equal("2026-12-24", rows[0].GetProperty("requested_date").GetString());
        Assert.Equal("Please prepare", rows[0].GetProperty("notes").GetString());
        Assert.Equal(stock.Lot.ToString(), rows[1].GetProperty("lot_id").GetString());
        Assert.Equal(1, (await pending.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(second.ToString(), (await decided.ReadJsonAsync()).GetProperty("data")[0].GetProperty("id").GetString());
        Assert.Equal(0, (await unknown.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await paged.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Approve_AWithdrawalReservesTheStockForTheCustomer()
    {
        var world = await factory.SeedInventoryWorldAsync("Portal");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var contact = await factory.AddContactAsync(world.Tenant, "Customer SA");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await factory.AddPortalRequestAsync(world.Tenant, contact, stock.Warehouse, stock.ItemA, ("withdrawal", 120m));

        using var response = await owner.PostAsJsonAsync($"{Root}/{id}/approve", new { decision_note = "Ready on Monday" });
        using var quants = await owner.GetAtAsync($"{InventoryTestSupport.Root}/quants?stock_item_id={stock.ItemA}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("approved", data.GetProperty("status").GetString());
        Assert.Equal("Ready on Monday", data.GetProperty("decision_note").GetString());
        Assert.Equal(JsonValueKind.String, data.GetProperty("decided_at").ValueKind);
        Assert.Equal(JsonValueKind.String, data.GetProperty("decided_by").ValueKind);
        Assert.Equal(JsonValueKind.String, data.GetProperty("stock_reservation_id").ValueKind);
        var quant = (await quants.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(120m, quant.GetProperty("reserved_quantity").GetDecimal());
        Assert.Equal(380m, quant.GetProperty("available_quantity").GetDecimal());
    }

    [Fact]
    public async Task Approve_ATransferNamingALot_ReservesOnlyThatLot()
    {
        var world = await factory.SeedInventoryWorldAsync("Portal");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var contact = await factory.AddContactAsync(world.Tenant, "Customer SA");
        _ = await factory.AddQuantAsync(world.Tenant, stock.OtherBin, stock.ItemA, 50m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await factory.AddPortalRequestAsync(world.Tenant, contact, stock.Warehouse, stock.ItemA, ("transfer", 30m), stock.Lot);

        using var response = await owner.PostAsJsonAsync($"{Root}/{id}/approve", new { });
        using var quants = await owner.GetAtAsync($"{InventoryTestSupport.Root}/quants?stock_item_id={stock.ItemA}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var reserved = (await quants.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToDictionary(q => q.GetProperty("warehouse_bin_id").GetString()!, q => q.GetProperty("reserved_quantity").GetDecimal());
        Assert.Equal(30m, reserved[stock.Bin.ToString()]);
        Assert.Equal(0m, reserved[stock.OtherBin.ToString()]);
    }

    [Fact]
    public async Task Approve_AReturnWaitsForTheGoods_AndReservesNothing()
    {
        var world = await factory.SeedInventoryWorldAsync("Portal");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var contact = await factory.AddContactAsync(world.Tenant, "Customer SA");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await factory.AddPortalRequestAsync(world.Tenant, contact, stock.Warehouse, stock.ItemA, ("return", 9000m));

        using var response = await owner.PostAsync($"{Root}/{id}/approve", content: null);
        using var quants = await owner.GetAtAsync($"{InventoryTestSupport.Root}/quants?stock_item_id={stock.ItemA}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("approved", data.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("stock_reservation_id").ValueKind);
        Assert.Equal(0m, (await quants.ReadJsonAsync()).GetProperty("data")[0].GetProperty("reserved_quantity").GetDecimal());
    }

    [Fact]
    public async Task Approve_RefusesWhatTheStockCannotCover_AndLeavesTheRequestPending()
    {
        var world = await factory.SeedInventoryWorldAsync("Portal");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var contact = await factory.AddContactAsync(world.Tenant, "Customer SA");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await factory.AddPortalRequestAsync(world.Tenant, contact, stock.Warehouse, stock.ItemA, ("withdrawal", 600m));

        using var response = await owner.PostAsJsonAsync($"{Root}/{id}/approve", new { });
        using var pending = await owner.GetAtAsync($"{Root}?status=pending");
        using var quants = await owner.GetAtAsync($"{InventoryTestSupport.Root}/quants?stock_item_id={stock.ItemA}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("inventory_reservation_insufficient_stock", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(1, (await pending.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0m, (await quants.ReadJsonAsync()).GetProperty("data")[0].GetProperty("reserved_quantity").GetDecimal());
    }

    [Fact]
    public async Task Reject_RecordsTheDecision_AndADecidedRequestCannotBeDecidedAgain()
    {
        var world = await factory.SeedInventoryWorldAsync("Portal");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var contact = await factory.AddContactAsync(world.Tenant, "Customer SA");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await factory.AddPortalRequestAsync(world.Tenant, contact, stock.Warehouse, stock.ItemA, ("withdrawal", 10m));

        using var rejected = await owner.PostAsJsonAsync($"{Root}/{id}/reject", new { decision_note = "Out of stock" });
        using var approveAfter = await owner.PostAsJsonAsync($"{Root}/{id}/approve", new { });
        using var rejectAfter = await owner.PostAsJsonAsync($"{Root}/{id}/reject", new { });

        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        var data = (await rejected.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("rejected", data.GetProperty("status").GetString());
        Assert.Equal("Out of stock", data.GetProperty("decision_note").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("stock_reservation_id").ValueKind);
        foreach (var response in new[] { approveAfter, rejectAfter })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.Equal("inventory_portal_request_decided", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        }
    }

    [Fact]
    public async Task Decisions_ValidateTheNote_AndFindTheRequest()
    {
        var world = await factory.SeedInventoryWorldAsync("Portal");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var contact = await factory.AddContactAsync(world.Tenant, "Customer SA");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await factory.AddPortalRequestAsync(world.Tenant, contact, stock.Warehouse, stock.ItemA, ("withdrawal", 10m));

        using var longApprove = await owner.PostAsJsonAsync($"{Root}/{id}/approve", new { decision_note = new string('x', 1001) });
        using var longReject = await owner.PostAsJsonAsync($"{Root}/{id}/reject", new { decision_note = new string('x', 1001) });
        using var typed = await owner.PostAsJsonAsync($"{Root}/{id}/approve", new { decision_note = 5 });
        using var missingApprove = await owner.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/approve", new { });
        using var missingReject = await owner.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/reject", new { });

        foreach (var response in new[] { longApprove, longReject, typed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).GetProperty("errors").TryGetProperty("decision_note", out _));
        }

        Assert.Equal(HttpStatusCode.NotFound, missingApprove.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingReject.StatusCode);
    }

    [Fact]
    public async Task Access_FollowsTheModuleAndTheTenant()
    {
        var world = await factory.SeedInventoryWorldAsync("Portal");
        var other = await factory.SeedInventoryWorldAsync("Other");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var contact = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var id = await factory.AddPortalRequestAsync(world.Tenant, contact, stock.Warehouse, stock.ItemA, ("withdrawal", 10m));
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var read = await reader.GetAtAsync(Root);
        using var approveByReader = await reader.PostAsJsonAsync($"{Root}/{id}/approve", new { });
        using var listByDenied = await denied.GetAtAsync(Root);
        using var listByStranger = await stranger.GetAtAsync(Root);
        using var approveByStranger = await stranger.PostAsJsonAsync($"{Root}/{id}/approve", new { });
        using var rejectByStranger = await stranger.PostAsJsonAsync($"{Root}/{id}/reject", new { });

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(1, (await read.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, approveByReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, listByDenied.StatusCode);
        Assert.Equal(0, (await listByStranger.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, approveByStranger.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, rejectByStranger.StatusCode);
    }
}
