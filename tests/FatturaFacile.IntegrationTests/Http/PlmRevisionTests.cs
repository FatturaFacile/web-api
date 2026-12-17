// <copyright file="PlmRevisionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The item revisions, compliance, viewer manifest, where-used impact, BOM comparison and dictionary of PLM.</summary>
/// <param name="factory">The API host.</param>
public sealed class PlmRevisionTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Items = "/api/v1/manufacturing/items";
    private const string Boms = "/api/v1/manufacturing/boms";
    private const string Plm = "/api/v1/plm";
    private const string Revisions = "/api/v1/plm/revisions";

    [Fact]
    public async Task Revisions_FollowTheirLifecycle()
    {
        var world = await factory.SeedPurchasesWorldAsync("PlmLifecycle");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var item = (await Create(client, Items, Item("PL-1", "finished_good", 0m))).Id();

        using var empty = await client.PostAsJsonAsync(Revisions, new { });
        using var invalid = await client.PostAsJsonAsync(Revisions, new
        {
            mfg_item_id = Guid.NewGuid(),
            revision = "A",
            parent_revision_id = Guid.NewGuid(),
            mbom_id = Guid.NewGuid(),
            routing_id = Guid.NewGuid(),
            lifecycle_state = "x",
        });
        using var wrongType = await client.PostAsJsonAsync(Revisions, new { mfg_item_id = item, revision = 1 });
        using var released = await client.PostAsJsonAsync(Revisions, new { mfg_item_id = item, revision = "A", lifecycle_state = "ReleasedForProduction" });
        var first = await Create(client, Revisions, new
        {
            mfg_item_id = item,
            revision = "A",
            engineering_part_number = "EPN-1",
            description = "First",
            cad_drawing_pdf_and_step_file_ids = new[] { new { name = "a.step" } },
            ebom_structure_json = new { parts = new[] { new { item_code = "PL-1" } } },
            rohs_and_reach_compliant = true,
        });
        var second = await Create(client, Revisions, new { mfg_item_id = item, revision = "B", parent_revision_id = first.Id() });
        using var taken = await client.PostAsJsonAsync(Revisions, new { mfg_item_id = item, revision = "A" });
        using var renameTaken = await client.PutAsJsonAsync($"{Revisions}/{second.Id()}", new { revision = "A" });
        using var jump = await client.PutAsJsonAsync($"{Revisions}/{first.Id()}", new { lifecycle_state = "ObsoleteBlocked" });
        using var reviewed = await client.PutAsJsonAsync($"{Revisions}/{first.Id()}", new { lifecycle_state = "UnderReview", change_summary = "Check", effective_from = "2026-02-01" });
        using var early = await client.PostAsync($"{Revisions}/{first.Id()}/obsolete", content: null);
        using var release = await client.PostAsync($"{Revisions}/{first.Id()}/release", content: null);
        using var releaseAgain = await client.PostAsync($"{Revisions}/{first.Id()}/release", content: null);
        using var releaseSecond = await client.PostAsync($"{Revisions}/{second.Id()}/release", content: null);
        using var changeReleased = await client.PutAsJsonAsync($"{Revisions}/{first.Id()}", new { description = "No" });
        using var deleteReleased = await client.DeleteAsync(new Uri($"{Revisions}/{first.Id()}", UriKind.Relative));
        using var obsolete = await client.PostAsync($"{Revisions}/{first.Id()}/obsolete", content: null);
        using var shown = await client.GetAtAsync($"{Revisions}/{first.Id()}");
        using var list = await client.GetAtAsync($"{Revisions}?mfg_item_id={item}&status=draft");
        using var badFilter = await client.GetAtAsync($"{Revisions}?status=x&mfg_item_id=x");
        using var deleted = await client.DeleteAsync(new Uri($"{Revisions}/{second.Id()}", UriKind.Relative));
        using var gone = await client.GetAtAsync($"{Revisions}/{second.Id()}");

        Assert.All([empty, invalid, wrongType, released, taken, renameTaken, jump, early, releaseAgain, releaseSecond, changeReleased, deleteReleased, badFilter], r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.All([reviewed, release, obsolete, shown, list], r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        Assert.Equal("2026-02-01", (await release.ReadJsonAsync()).GetProperty("data").GetProperty("effective_from").GetString());
        var data = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("obsolete", data.GetProperty("status").GetString());
        Assert.True(data.GetProperty("mes_drawing_obsolete_watermark").GetBoolean());
        Assert.Equal("PL-1", data.GetProperty("item").GetProperty("item_code").GetString());
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);

        using var manifest = await client.GetAtAsync($"{Revisions}/{first.Id()}/viewer-manifest");
        var viewer = (await manifest.ReadJsonAsync()).GetProperty("data");
        Assert.True(viewer.GetProperty("obsolete_watermark").GetBoolean());
        Assert.False(string.IsNullOrEmpty(viewer.GetProperty("watermark_label").GetString()));
        Assert.Equal(1, viewer.GetProperty("ebom_parts").GetArrayLength());
        Assert.Equal(1, viewer.GetProperty("attachments").GetArrayLength());
    }

    [Fact]
    public async Task Compliance_ReadsTheBill_AndKeepsTheDossier()
    {
        var world = await factory.SeedPurchasesWorldAsync("PlmCompliance");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var part = (await Create(client, Items, Item("CO-P", "raw_material", 1m))).Id();
        var product = (await Create(client, Items, Item("CO-F", "finished_good", 0m))).Id();
        var bom = (await Create(client, Boms, Bom(product, part, 2))).Id();
        _ = await Create(client, Revisions, new { mfg_item_id = part, revision = "A" });
        var revision = (await Create(client, Revisions, new { mfg_item_id = product, revision = "A", mbom_id = bom })).Id();
        var url = $"{Revisions}/{revision}/compliance";

        using var before = await client.GetAtAsync(url);
        using var unknown = await client.GetAtAsync(url + "?strategy=x");
        using var invalid = await client.PostAsJsonAsync(url, new { rohs_and_reach_compliant = (bool?)null, checklist_items_json = new[] { new { code = string.Empty } } });
        using var saved = await client.PostAsJsonAsync(url, new { rohs_and_reach_compliant = true, conflict_minerals_compliant = true, technical_file_ref = "TF-1" });
        using var again = await client.PostAsJsonAsync(url, new { dossier_code = "D-1", checklist_items_json = new[] { new { code = "X", status = "completed" } } });
        using var missing = await client.GetAtAsync($"{Revisions}/{Guid.NewGuid()}/compliance");

        var first = (await before.ReadJsonAsync()).GetProperty("data");
        Assert.False(first.GetProperty("overall_compliant").GetBoolean());
        Assert.Equal(1, first.GetProperty("bom_components_checked").GetInt32());
        Assert.Equal("CO-P", first.GetProperty("non_compliant_components")[0].GetProperty("item_code").GetString());
        Assert.All([unknown, invalid], r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.True((await saved.ReadJsonAsync()).GetProperty("data").GetProperty("iso_audit_readiness").GetProperty("ISO_9001").GetProperty("ready").GetBoolean());
        Assert.Equal("X", (await again.ReadJsonAsync()).GetProperty("data").GetProperty("checklist")[0].GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task BomDiff_AndWhereUsed_ShowTheImpact()
    {
        var world = await factory.SeedPurchasesWorldAsync("PlmImpact");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var part = (await Create(client, Items, Item("IM-P", "raw_material", 2m))).Id();
        var other = (await Create(client, Items, Item("IM-Q", "raw_material", 5m))).Id();
        var product = (await Create(client, Items, Item("IM-F", "finished_good", 0m))).Id();
        var older = (await Create(client, Boms, Bom(product, part, 2))).Id();
        using var activate = await client.PostAsync($"{Boms}/{older}/activate", content: null);
        var newer = (await Create(client, Boms, Bom(product, other, 1, "B"))).Id();
        var from = (await Create(client, Revisions, new { mfg_item_id = product, revision = "A", mbom_id = older })).Id();
        var to = (await Create(client, Revisions, new
        {
            mfg_item_id = product,
            revision = "B",
            mbom_id = newer,
            ebom_structure_json = new { parts = new object[] { new { item_code = "IM-P", quantity = "3" }, new { item_code = "NEW", unit_cost = 4, quantity = 1, parent_code = "IM-P", level = 2 } } },
        })).Id();
        await SeedSupplyAsync(world, Guid.Parse(part), floor);

        using var byBoms = await client.GetAtAsync($"{Plm}/bom-diff?from_bom_id={older}&to_bom_id={newer}");
        using var byRevisions = await client.GetAtAsync($"{Plm}/bom-diff?from_revision_id={from}&to_revision_id={to}");
        using var engineering = await client.GetAtAsync($"{Plm}/bom-diff?revision_id={to}");
        using var nothing = await client.GetAtAsync($"{Plm}/bom-diff");
        using var badId = await client.GetAtAsync($"{Plm}/bom-diff?from_bom_id=x");
        using var unknownBom = await client.GetAtAsync($"{Plm}/bom-diff?from_bom_id={Guid.NewGuid()}&to_bom_id={newer}");
        using var unknownRevision = await client.GetAtAsync($"{Plm}/bom-diff?revision_id={Guid.NewGuid()}");
        using var impact = await client.GetAtAsync($"{Plm}/where-used/{part}");
        using var badDate = await client.GetAtAsync($"{Plm}/where-used/{part}?date=x");
        using var unknownItem = await client.GetAtAsync($"{Plm}/where-used/{Guid.NewGuid()}");

        var diff = (await byBoms.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, diff.GetProperty("summary").GetProperty("added").GetInt32());
        Assert.Equal(1m, diff.GetProperty("cost_rollup").GetProperty("cost_delta").GetDecimal());
        Assert.Equal(HttpStatusCode.OK, byRevisions.StatusCode);
        var parts = (await engineering.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("eBOM (CAD)", parts.GetProperty("to_label").GetString());
        Assert.Equal(2, parts.GetProperty("summary").GetProperty("added").GetInt32());
        Assert.All([nothing, badId, badDate], r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.All([unknownBom, unknownRevision, unknownItem], r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        var used = (await impact.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("IM-F", used.GetProperty("top_level")[0].GetProperty("item_code").GetString());
        Assert.Equal(7m, used.GetProperty("open_purchase_orders")[0].GetProperty("open_quantity").GetDecimal());
        Assert.Equal(0, used.GetProperty("open_production_orders").GetArrayLength());
        Assert.Contains(used.GetProperty("warehouse_stock_lots").EnumerateArray(), s => s.GetProperty("is_quarantined").GetBoolean());
    }

    [Fact]
    public async Task Dictionary_IsLocalized_AndReadersCannotWrite()
    {
        var world = await factory.SeedPurchasesWorldAsync("PlmDictionary");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var dictionary = await client.GetAtAsync($"{Plm}/dictionary?locale=de-CH");
        using var write = await client.PostAsJsonAsync(Revisions, new { revision = "A" });

        var data = (await dictionary.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("de-CH", data.GetProperty("locale").GetString());
        Assert.Equal("Technisches Büro", data.GetProperty("translations").GetProperty("PLM.DEPT_ENGINEERING").GetString());
        Assert.Equal(5, data.GetProperty("enums").GetProperty("lifecycle_states").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
    }

    private static object Item(string code, string type, decimal cost) => new { item_code = code, name = code, item_type = type, standard_cost = cost };

    private static object Bom(string item, string component, decimal quantity, string revision = "A") => new
    {
        mfg_item_id = item,
        name = "Bill",
        revision,
        components = new[] { new { component_item_id = component, quantity_per = quantity } },
    };

    private static async Task<JsonElement> Create(HttpClient client, string url, object body)
    {
        using var response = await client.PostAsJsonAsync(url, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private async Task SeedSupplyAsync(PurchasesWorld world, Guid itemId, WmsFloorWorld floor) =>
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var product = Guid.NewGuid();
            var item = await ctx.Set<ManufacturingItem>().IgnoreQueryFilters().SingleAsync(i => i.Id == itemId);
            item.ProductId = product;
            item.StockItemId = floor.Fast;
            var order = new PurchaseOrder(world.Supplier, "PO-PLM-1", new DateOnly(2026, 3, 1), "CHF");
            order.AssignTenant(world.Tenant);
            _ = ctx.Set<PurchaseOrder>().Add(order);
            var line = new PurchaseOrderItem(order.Id, "Part", 10m, 2m, 0m);
            line.AssignTenant(world.Tenant);
            line.SetProduct(product);
            line.Receive(3m);
            _ = ctx.Set<PurchaseOrderItem>().Add(line);
            var lot = new StockLot(floor.Fast, "LOT-PLM");
            lot.AssignTenant(world.Tenant);
            _ = ctx.Set<StockLot>().Add(lot);
            _ = await ctx.SaveChangesAsync();
            ctx.Entry(lot).Property(nameof(StockLot.IsQuarantined)).CurrentValue = true;
            var quant = new StockQuant(floor.PickFar, floor.Fast, lot.Id);
            quant.AssignTenant(world.Tenant);
            quant.Add(8m);
            _ = ctx.Set<StockQuant>().Add(quant);
            return await ctx.SaveChangesAsync();
        });
}
