// <copyright file="PlmChangeOrderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The engineering change orders of PLM.</summary>
/// <param name="factory">The API host.</param>
public sealed class PlmChangeOrderTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Items = "/api/v1/manufacturing/items";
    private const string Boms = "/api/v1/manufacturing/boms";
    private const string Revisions = "/api/v1/plm/revisions";
    private const string Orders = "/api/v1/plm/change-orders";
    private static readonly string[] Departments = ["Engineering", "Quality", "Purchasing", "Production"];

    [Fact]
    public async Task Orders_AreDraftedApprovedInSequenceAndImplemented()
    {
        var world = await factory.SeedPurchasesWorldAsync("PlmOrders");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var me = await OwnerIdAsync(world.OwnerEmail);
        var item = (await Create(client, Items, Item("EC-1", "finished_good"))).Id();
        var first = (await Create(client, Revisions, new { mfg_item_id = item, revision = "A" })).Id();
        using var released = await client.PostAsync($"{Revisions}/{first}/release", content: null);

        using var empty = await client.PostAsJsonAsync(Orders, new { });
        using var invalid = await client.PostAsJsonAsync(Orders, new
        {
            code = "X",
            title = "t",
            reason = "r",
            change_type = "x",
            approvers = new[] { "x" },
            affected_items = new[] { new { mfg_item_id = Guid.NewGuid(), to_revision = "B", disposition_rule = "x" } },
            affected_boms = new[] { new { bom_id = Guid.NewGuid() } },
        });
        using var stranger = await client.PostAsJsonAsync(Orders, new { code = "X", title = "t", reason = "r", approvers = new[] { Guid.NewGuid() } });
        var created = await Create(client, Orders, new
        {
            code = "ECO-1",
            title = "Change",
            reason = "Why",
            approvers = new[] { me },
            affected_items = new[] { new { mfg_item_id = item, to_revision = "B" } },
        });
        var url = $"{Orders}/{created.Id()}";
        using var taken = await client.PostAsJsonAsync(Orders, new { code = "ECO-1", title = "t", reason = "r" });
        using var updated = await client.PutAsJsonAsync(url, new { priority = "high", effective_date = "2026-05-01", approvers = new[] { me } });
        using var early = await client.PostAsync($"{url}/implement", content: null);
        using var notInReview = await client.PostAsJsonAsync($"{url}/decide", new { decision = "approve" });
        using var submitted = await client.PostAsync($"{url}/submit", content: null);
        using var frozen = await client.PutAsJsonAsync(url, new { priority = "low" });
        using var waiting = await client.GetAtAsync($"{Orders}?awaiting_me=1&search=eco&status=in_review&priority=high&change_type=design");
        using var badFilter = await client.GetAtAsync($"{Orders}?status=x&awaiting_me=x");
        using var noComment = await client.PostAsJsonAsync($"{url}/decide", new { decision = "reject" });
        using var approved = await client.PostAsJsonAsync($"{url}/decide", new { decision = "approve" });
        using var implemented = await client.PostAsync($"{url}/implement", content: null);
        using var cancel = await client.PostAsync($"{url}/cancel", content: null);
        using var delete = await client.DeleteAsync(new Uri(url, UriKind.Relative));
        using var revisions = await client.GetAtAsync($"{Revisions}?mfg_item_id={item}");
        using var shown = await client.GetAtAsync(url);
        using var missing = await client.GetAtAsync($"{Orders}/{Guid.NewGuid()}");

        Assert.All([empty, invalid, stranger, taken, early, notInReview, frozen, badFilter, noComment, cancel, delete], r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.All([released, updated, submitted, waiting, approved, implemented, shown], r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        Assert.Equal(1, (await waiting.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var data = (await implemented.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("implemented", data.GetProperty("status").GetString());
        Assert.StartsWith("ECN-", data.GetProperty("ecn_number").GetString(), StringComparison.Ordinal);
        var rows = (await revisions.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToDictionary(r => r.GetProperty("revision").GetString()!, StringComparer.Ordinal);
        Assert.Equal("obsolete", rows["A"].GetProperty("status").GetString());
        Assert.Equal("ReleasedForProduction", rows["B"].GetProperty("lifecycle_state").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Orders_AreRejectedCancelledAndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("PlmOrderEnds");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var me = await OwnerIdAsync(world.OwnerEmail);
        var item = (await Create(client, Items, Item("ER-1", "finished_good"))).Id();
        object Body(string code) => new { code, title = "t", reason = "r", approvers = new[] { me }, affected_items = new[] { new { mfg_item_id = item, to_revision = "B" } } };
        var rejected = $"{Orders}/{(await Create(client, Orders, Body("R-1"))).Id()}";
        var bare = $"{Orders}/{(await Create(client, Orders, new { code = "R-2", title = "t", reason = "r" })).Id()}";
        var removed = $"{Orders}/{(await Create(client, Orders, Body("R-3"))).Id()}";

        using var noApprovers = await client.PostAsync($"{bare}/submit", content: null);
        using var nothing = await client.PostAsJsonAsync($"{bare}/department-signoff", new { department = "Quality", decision = "approve" });
        using var submitted = await client.PostAsync($"{rejected}/submit", content: null);
        using var rejection = await client.PostAsJsonAsync($"{rejected}/decide", new { decision = "reject", comment = "No" });
        using var again = await client.PostAsync($"{rejected}/cancel", content: null);
        using var cancelled = await client.PostAsync($"{bare}/cancel", content: null);
        using var deleted = await client.DeleteAsync(new Uri(removed, UriKind.Relative));
        using var gone = await client.GetAtAsync(removed);
        using var reused = await client.PostAsJsonAsync(Orders, Body("R-3"));

        Assert.All([noApprovers, nothing, again], r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal("No", (await rejection.ReadJsonAsync()).GetProperty("data").GetProperty("rejection_reason").GetString());
        Assert.All([submitted, cancelled], r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.Created, reused.StatusCode);
    }

    [Fact]
    public async Task Cutover_NeedsFourSignoffsAndUsesUpTheStock()
    {
        var world = await factory.SeedPurchasesWorldAsync("PlmCutover");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var item = (await Create(client, Items, Item("CU-1", "finished_good"))).Id();
        var part = (await Create(client, Items, Item("CU-P", "raw_material"))).Id();
        await SeedStockAsync(world, Guid.Parse(item), reserve: false);
        var first = (await Create(client, Revisions, new { mfg_item_id = item, revision = "A" })).Id();
        using var released = await client.PostAsync($"{Revisions}/{first}/release", content: null);
        _ = await Create(client, Revisions, new { mfg_item_id = item, revision = "B" });
        var bom = (await Create(client, Boms, new { mfg_item_id = item, name = "Bill", components = new[] { new { component_item_id = part, quantity_per = 2m } } })).Id();
        var order = await Create(client, Orders, new
        {
            code = "CU-1",
            title = "t",
            reason = "r",
            affected_items = new[] { new { mfg_item_id = item, to_revision = "B" } },
            affected_boms = new[] { new { bom_id = bom } },
        });
        var url = $"{Orders}/{order.Id()}";

        using var skip = await client.PostAsJsonAsync($"{url}/advance-stage", new { workflow_stage = "EcnReleased" });
        using var unknown = await client.PostAsJsonAsync($"{url}/advance-stage", new { workflow_stage = "x" });
        using var submitted = await client.PostAsJsonAsync($"{url}/advance-stage", new { workflow_stage = "EcrSubmitted" });
        using var same = await client.PostAsJsonAsync($"{url}/advance-stage", new { workflow_stage = "EcrSubmitted" });
        using var evaluation = await client.PostAsJsonAsync($"{url}/advance-stage", new { workflow_stage = "UnderEvaluation" });
        using var unsigned = await client.PostAsJsonAsync($"{url}/advance-stage", new { workflow_stage = "EcoApproved" });
        using var early = await client.PostAsync($"{url}/execute-cutover", content: null);
        using var invalid = await client.PostAsJsonAsync($"{url}/department-signoff", new { department = "x", decision = "reject" });
        foreach (var department in Departments)
        {
            using var signed = await client.PostAsJsonAsync($"{url}/department-signoff", new { department, decision = "approve" });
            Assert.Equal(HttpStatusCode.OK, signed.StatusCode);
        }

        using var cutover = await client.PostAsJsonAsync($"{url}/execute-cutover", new { lot_serial_cutover_code = "L-1" });
        using var twice = await client.PostAsync($"{url}/execute-cutover", content: null);
        using var closed = await client.PostAsJsonAsync($"{url}/advance-stage", new { workflow_stage = "Closed" });
        using var revisions = await client.GetAtAsync($"{Revisions}?mfg_item_id={item}");

        Assert.All([skip, unknown, unsigned, early, invalid, twice], r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.All([released, submitted, same, evaluation, cutover, closed], r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        var data = (await cutover.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("active", data.GetProperty("affected_boms")[0].GetProperty("bom_status").GetString());
        Assert.Equal("L-1", data.GetProperty("affected_items")[0].GetProperty("lot_serial_cutover").GetString());
        var rows = (await revisions.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToDictionary(r => r.GetProperty("revision").GetString()!, StringComparer.Ordinal);
        Assert.Equal("PhaseOut_UseUpStock", rows["A"].GetProperty("lifecycle_state").GetString());
        Assert.Equal("ReleasedForProduction", rows["B"].GetProperty("lifecycle_state").GetString());
    }

    [Fact]
    public async Task Cutover_ForSafetyQuarantinesTheStock()
    {
        var world = await factory.SeedPurchasesWorldAsync("PlmSafety");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var item = (await Create(client, Items, Item("SF-1", "finished_good"))).Id();
        await SeedStockAsync(world, Guid.Parse(item), reserve: true);
        var order = await Create(client, Orders, new
        {
            code = "SF-1",
            title = "t",
            reason = "r",
            change_reason = "QualitySafetyFix",
            affected_items = new[] { new { mfg_item_id = item, to_revision = "B" } },
        });
        var url = $"{Orders}/{order.Id()}";
        foreach (var department in Departments)
        {
            using var signed = await client.PostAsJsonAsync($"{url}/department-signoff", new { department, decision = "approve" });
            Assert.Equal(HttpStatusCode.OK, signed.StatusCode);
        }

        using var cutover = await client.PostAsync($"{url}/execute-cutover", content: null);

        Assert.Equal(HttpStatusCode.OK, cutover.StatusCode);
        var data = (await cutover.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("ScrapImmediately", data.GetProperty("existing_stock_disposition_rule").GetString());
        Assert.Equal(1, data.GetProperty("cutover_summary_json").GetProperty("quarantined_lots_count").GetInt32());
        var active = await factory.InGlobalScopeAsync(ctx => ctx.Set<StockReservation>().IgnoreQueryFilters()
            .CountAsync(r => r.TenantId == world.Tenant && r.Status == StockReservation.Active));
        Assert.Equal(0, active);
    }

    [Fact]
    public async Task Signoffs_AreReservedToApprovers()
    {
        var world = await factory.SeedPurchasesWorldAsync("PlmSigners");
        var email = $"plm-member-{Guid.NewGuid():N}@api.test";
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await TestData.AddUserAsync(ctx, email, activeTenantId: world.Tenant);
            return await TestData.AddMembershipAsync(ctx, world.Tenant, user.Id, TenantRoles.Member, "plm.read", "plm.write");
        });
        using var client = await factory.CreateBearerClientAsync(email);

        using var response = await client.PostAsJsonAsync($"{Orders}/{Guid.NewGuid()}/department-signoff", new { department = "Quality", decision = "approve" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private static object Item(string code, string type) => new { item_code = code, name = code, item_type = type };

    private static async Task<JsonElement> Create(HttpClient client, string url, object body)
    {
        using var response = await client.PostAsJsonAsync(url, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private Task<Guid> OwnerIdAsync(string email) =>
        factory.InGlobalScopeAsync(ctx => ctx.Users.Where(u => u.Email == email).Select(u => u.Id).SingleAsync());

    private async Task SeedStockAsync(PurchasesWorld world, Guid itemId, bool reserve)
    {
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var item = await ctx.Set<ManufacturingItem>().IgnoreQueryFilters().SingleAsync(i => i.Id == itemId);
            item.StockItemId = floor.Fast;
            var lot = new StockLot(floor.Fast, "LOT-ECO");
            lot.AssignTenant(world.Tenant);
            _ = ctx.Set<StockLot>().Add(lot);
            var quant = new StockQuant(floor.PickFar, floor.Fast, lot.Id);
            quant.AssignTenant(world.Tenant);
            quant.Add(8m);
            _ = ctx.Set<StockQuant>().Add(quant);
            if (reserve)
            {
                var reservation = new StockReservation(floor.Fast, floor.Warehouse, 1m);
                reservation.AssignTenant(world.Tenant);
                _ = ctx.Set<StockReservation>().Add(reservation);
            }

            return await ctx.SaveChangesAsync();
        });
    }
}
