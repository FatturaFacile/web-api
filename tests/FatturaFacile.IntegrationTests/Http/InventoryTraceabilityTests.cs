// <copyright file="InventoryTraceabilityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryTraceabilityTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/lots";

    [Fact]
    public async Task Traceability_WalksBackToTheComponents_AndForwardToTheDerivedLots()
    {
        var world = await factory.SeedInventoryWorldAsync("Trace");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var supplier = await AddSupplierAsync(world.Tenant, "Acme Flour");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var raw = await CreateLotAsync(owner, stock.ItemB, "RAW-T", new { supplier_id = supplier, supplier_lot_number = "SUP-9", manufacturing_date = "2026-01-02", coa_reference = "COA-7" });
        var middle = await CreateLotAsync(owner, stock.ItemB, "MID-T");
        var top = await CreateLotAsync(owner, stock.ItemB, "TOP-T");
        var order = Guid.NewGuid();
        await LinkAsync(owner, middle, raw, new { quantity_consumed = 2.5m, production_order_id = order });
        await LinkAsync(owner, top, middle, new { quantity_consumed = 1m });

        using var backward = await owner.GetAtAsync($"{Root}/{top}/traceability");
        using var forward = await owner.GetAtAsync($"{Root}/{raw}/traceability?direction=forward");
        using var unknown = await owner.GetAtAsync($"{Root}/{Guid.NewGuid()}/traceability");

        var topNode = (await backward.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("TOP-T", topNode.GetProperty("lot_number").GetString());
        Assert.Equal(0, topNode.GetProperty("deliveries").GetArrayLength());
        var middleNode = topNode.GetProperty("lots")[0];
        Assert.Equal("MID-T", middleNode.GetProperty("lot_number").GetString());
        Assert.Equal(1m, middleNode.GetProperty("quantity_consumed").GetDecimal());
        var rawNode = middleNode.GetProperty("lots")[0];
        Assert.Equal("RAW-T", rawNode.GetProperty("lot_number").GetString());
        Assert.Equal(2.5m, rawNode.GetProperty("quantity_consumed").GetDecimal());
        Assert.Equal(order.ToString(), rawNode.GetProperty("production_order_id").GetString());
        Assert.Equal("Acme Flour", rawNode.GetProperty("supplier_name").GetString());
        Assert.Equal("SUP-9", rawNode.GetProperty("supplier_lot_number").GetString());
        Assert.Equal("2026-01-02", rawNode.GetProperty("production_date").GetString());
        Assert.Equal("COA-7", rawNode.GetProperty("coa_reference").GetString());
        Assert.False(rawNode.GetProperty("has_coa").GetBoolean());
        Assert.Equal("released", rawNode.GetProperty("compliance_status").GetString());
        Assert.Equal(0, rawNode.GetProperty("lots").GetArrayLength());

        var rootNode = (await forward.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("RAW-T", rootNode.GetProperty("lot_number").GetString());
        Assert.Equal("MID-T", rootNode.GetProperty("lots")[0].GetProperty("lot_number").GetString());
        Assert.Equal("TOP-T", rootNode.GetProperty("lots")[0].GetProperty("lots")[0].GetProperty("lot_number").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Traceability_ListsTheSerialNumbersOfALot_AndSurvivesALoop()
    {
        var world = await factory.SeedInventoryWorldAsync("Trace");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await AddSerialAsync(world.Tenant, stock, "SN-1", restricted: false);
        await AddSerialAsync(world.Tenant, stock, "SN-2", restricted: true);
        var other = await AddLotRowAsync(world.Tenant, stock.ItemB, "LOOP-B");
        await AddRawLinkAsync(world.Tenant, stock.Lot, other);
        await AddRawLinkAsync(world.Tenant, other, stock.Lot);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var tree = await owner.GetAtAsync($"{Root}/{stock.Lot}/traceability");
        using var graph = await owner.GetAtAsync($"{Root}/{stock.Lot}/graph");

        var node = (await tree.ReadJsonAsync()).GetProperty("data");
        var serials = node.GetProperty("serials").EnumerateArray().ToList();
        Assert.Equal(["SN-1", "SN-2"], serials.Select(s => s.GetProperty("serial_number").GetString()));
        Assert.Equal("released", serials[0].GetProperty("compliance_status").GetString());
        Assert.Equal("blocked", serials[1].GetProperty("compliance_status").GetString());
        Assert.Equal(1, node.GetProperty("lots").GetArrayLength());
        Assert.Equal(0, node.GetProperty("lots")[0].GetProperty("lots").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, graph.StatusCode);
    }

    [Fact]
    public async Task Graph_DrawsTheSupplier_TheProductionOrders_TheStockAndTheSerials()
    {
        var world = await factory.SeedInventoryWorldAsync("Graph");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var supplier = await AddSupplierAsync(world.Tenant, "Acme Flour");
        await AddSerialAsync(world.Tenant, stock, "SN-G", restricted: true);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var patched = await owner.PatchAsJsonAsync($"{Root}/{stock.Lot}", new { supplier_id = supplier, supplier_lot_number = "SUP-1" });
        Assert.Equal(HttpStatusCode.OK, patched.StatusCode);
        var raw = await CreateLotAsync(owner, stock.ItemB, "G-RAW");
        var top = await CreateLotAsync(owner, stock.ItemB, "G-TOP", new { lot_level = "packaged" });
        var order = Guid.NewGuid();
        await LinkAsync(owner, stock.Lot, raw, new { quantity_consumed = 4m });
        await LinkAsync(owner, top, stock.Lot, new { quantity_consumed = 3m, production_order_id = order });

        using var both = await owner.GetAtAsync($"{Root}/{stock.Lot}/graph");
        using var backward = await owner.GetAtAsync($"{Root}/{stock.Lot}/graph?direction=backward");
        using var forward = await owner.GetAtAsync($"{Root}/{stock.Lot}/graph?direction=forward");
        using var invalid = await owner.GetAtAsync($"{Root}/{stock.Lot}/graph?direction=sideways");
        using var unknown = await owner.GetAtAsync($"{Root}/{Guid.NewGuid()}/graph");

        var graph = (await both.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("both", graph.GetProperty("direction").GetString());
        Assert.Equal($"lot:{stock.Lot}", graph.GetProperty("root").GetProperty("node_id").GetString());
        var nodes = graph.GetProperty("nodes").EnumerateArray().ToList();
        string Type(string id) => nodes.Single(n => string.Equals(n.GetProperty("id").GetString(), id, StringComparison.Ordinal)).GetProperty("node_type").GetString()!;
        Assert.Equal("raw_lot", Type($"lot:{stock.Lot}"));
        Assert.Equal("raw_lot", Type($"lot:{raw}"));
        Assert.Equal("finished_lot", Type($"lot:{top}"));
        Assert.Equal("supplier", Type($"supplier:{supplier}"));
        Assert.Equal("production_order", Type($"mo:{order}"));
        Assert.Equal("warehouse_stock", Type($"stock:{stock.Lot}:{stock.Bin}"));
        Assert.Equal("serial", nodes.Single(n => string.Equals(n.GetProperty("node_type").GetString(), "serial", StringComparison.Ordinal)).GetProperty("node_type").GetString());
        var rootNode = nodes.Single(n => string.Equals(n.GetProperty("id").GetString(), $"lot:{stock.Lot}", StringComparison.Ordinal));
        Assert.Equal("root", rootNode.GetProperty("direction").GetString());
        Assert.Equal(0, rootNode.GetProperty("level").GetInt32());
        var edgeTypes = graph.GetProperty("edges").EnumerateArray().Select(e => e.GetProperty("event_type").GetString()).ToList();
        Assert.Contains("inbound", edgeTypes);
        Assert.Contains("transformation", edgeTypes);
        Assert.Contains("internal", edgeTypes);
        Assert.Contains("serial_assignment", edgeTypes);
        var summary = graph.GetProperty("summary");
        Assert.Equal(nodes.Count, summary.GetProperty("total_nodes").GetInt32());
        Assert.Equal(2, summary.GetProperty("raw_material_lots_count").GetInt32());
        Assert.Equal(1, summary.GetProperty("production_orders_count").GetInt32());
        Assert.Equal(3, summary.GetProperty("affected_lots_count").GetInt32());
        Assert.Equal(1, summary.GetProperty("affected_serials_count").GetInt32());
        Assert.Equal(1, summary.GetProperty("blocked_or_quarantined_count").GetInt32());
        Assert.True(summary.GetProperty("upstream_depth").GetInt32() >= 1);
        Assert.True(summary.GetProperty("downstream_depth").GetInt32() >= 2);

        var backwardNodes = (await backward.ReadJsonAsync()).GetProperty("data").GetProperty("nodes").EnumerateArray().Select(n => n.GetProperty("id").GetString()).ToList();
        var forwardNodes = (await forward.ReadJsonAsync()).GetProperty("data").GetProperty("nodes").EnumerateArray().Select(n => n.GetProperty("id").GetString()).ToList();
        Assert.Contains($"lot:{raw}", backwardNodes);
        Assert.DoesNotContain($"lot:{top}", backwardNodes);
        Assert.Contains($"lot:{top}", forwardNodes);
        Assert.DoesNotContain($"lot:{raw}", forwardNodes);
        Assert.Equal("both", (await invalid.ReadJsonAsync()).GetProperty("data").GetProperty("direction").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Recall_ReportsTheLotsMadeFromTheLot_AndQuarantinesThemOnRequest()
    {
        var world = await factory.SeedInventoryWorldAsync("Recall");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var supplier = await AddSupplierAsync(world.Tenant, "Acme Flour");
        await AddSerialAsync(world.Tenant, stock, "SN-R", restricted: false);
        await AddIssueAsync(world.Tenant, stock, 4m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var patched = await owner.PatchAsJsonAsync($"{Root}/{stock.Lot}", new { supplier_id = supplier });
        Assert.Equal(HttpStatusCode.OK, patched.StatusCode);
        var top = await CreateLotAsync(owner, stock.ItemB, "R-TOP");
        var other = await CreateLotAsync(owner, stock.ItemB, "R-FREE");
        await LinkAsync(owner, top, stock.Lot, new { quantity_consumed = 2.5m });

        using var report = await owner.GetAtAsync($"{Root}/{stock.Lot}/recall");
        using var again = await owner.GetAtAsync($"{Root}/{top}");

        var data = (await report.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Acme Flour", data.GetProperty("supplier_name").GetString());
        Assert.False(data.GetProperty("quarantined").GetBoolean());
        Assert.Equal("released", (await again.ReadJsonAsync()).GetProperty("data").GetProperty("compliance_status").GetString());
        var affected = data.GetProperty("affected_lots").EnumerateArray().ToList();
        Assert.Equal(2, affected.Count);
        var rootLot = affected.Single(l => string.Equals(l.GetProperty("lot_id").GetString(), stock.Lot.ToString(), StringComparison.Ordinal));
        Assert.Equal(500m, rootLot.GetProperty("on_hand").GetDecimal());
        Assert.Equal(1, rootLot.GetProperty("stock").GetArrayLength());
        Assert.Equal("B1", rootLot.GetProperty("stock")[0].GetProperty("bin_code").GetString());
        Assert.Equal("storage", rootLot.GetProperty("stock")[0].GetProperty("zone_type").GetString());
        Assert.Equal(1, rootLot.GetProperty("issues").GetArrayLength());
        Assert.Equal(4m, rootLot.GetProperty("issues")[0].GetProperty("quantity").GetDecimal());
        Assert.Equal(0, rootLot.GetProperty("deliveries").GetArrayLength());
        Assert.Equal(2, data.GetProperty("totals").GetProperty("lots").GetInt32());
        Assert.Equal(500m, data.GetProperty("totals").GetProperty("on_hand").GetDecimal());
        var kpis = data.GetProperty("kpis");
        Assert.Equal(502.5m, kpis.GetProperty("total_received").GetDecimal());
        Assert.Equal(2.5m, kpis.GetProperty("total_produced").GetDecimal());
        Assert.Equal(2.5m, kpis.GetProperty("total_consumed_in_production").GetDecimal());
        Assert.Equal(500m, kpis.GetProperty("remaining_on_hand").GetDecimal());
        Assert.Equal(500m, kpis.GetProperty("remaining_available").GetDecimal());
        Assert.Equal(0m, kpis.GetProperty("quarantined_or_blocked_qty").GetDecimal());
        Assert.Equal(1, kpis.GetProperty("affected_serials_count").GetInt32());
        Assert.Equal(1, data.GetProperty("warehouse_breakdown").GetArrayLength());
        Assert.Equal(1, data.GetProperty("affected_serials").GetArrayLength());
        Assert.Equal(0, data.GetProperty("customers").GetArrayLength());
        Assert.Equal(0, data.GetProperty("customer_deliveries").GetArrayLength());

        using var recall = await owner.PostAsJsonAsync($"{Root}/{stock.Lot}/recall", new { reason = "Allergen found", compliance_status = "blocked" });
        using var rootShown = await owner.GetAtAsync($"{Root}/{stock.Lot}");
        using var topShown = await owner.GetAtAsync($"{Root}/{top}");
        using var otherShown = await owner.GetAtAsync($"{Root}/{other}");

        var recalled = (await recall.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, recall.StatusCode);
        Assert.True(recalled.GetProperty("quarantined").GetBoolean());
        Assert.Equal("blocked", recalled.GetProperty("compliance_status").GetString());
        Assert.Equal("Allergen found", recalled.GetProperty("block_reason").GetString());
        Assert.Equal(500m, recalled.GetProperty("kpis").GetProperty("quarantined_or_blocked_qty").GetDecimal());
        Assert.Equal("blocked", (await rootShown.ReadJsonAsync()).GetProperty("data").GetProperty("compliance_status").GetString());
        Assert.Equal("blocked", (await topShown.ReadJsonAsync()).GetProperty("data").GetProperty("compliance_status").GetString());
        Assert.Equal("released", (await otherShown.ReadJsonAsync()).GetProperty("data").GetProperty("compliance_status").GetString());
    }

    [Fact]
    public async Task Recall_CanSkipTheQuarantine_OrTheCascade()
    {
        var world = await factory.SeedInventoryWorldAsync("Recall");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var top = await CreateLotAsync(owner, stock.ItemB, "S-TOP");
        await LinkAsync(owner, top, stock.Lot, null);

        using var dry = await owner.PostAsJsonAsync($"{Root}/{stock.Lot}/recall", new { quarantine = false });
        using var afterDry = await owner.GetAtAsync($"{Root}/{stock.Lot}");
        using var narrow = await owner.PostAsJsonAsync($"{Root}/{stock.Lot}/recall", new { cascade_downstream = false });
        using var rootShown = await owner.GetAtAsync($"{Root}/{stock.Lot}");
        using var topShown = await owner.GetAtAsync($"{Root}/{top}");
        using var empty = await owner.PostAsync($"{Root}/{top}/recall", content: null);

        Assert.False((await dry.ReadJsonAsync()).GetProperty("data").GetProperty("quarantined").GetBoolean());
        Assert.Equal("released", (await afterDry.ReadJsonAsync()).GetProperty("data").GetProperty("compliance_status").GetString());
        Assert.Equal(2, (await narrow.ReadJsonAsync()).GetProperty("data").GetProperty("affected_lots").GetArrayLength());
        Assert.Equal("quarantine", (await rootShown.ReadJsonAsync()).GetProperty("data").GetProperty("compliance_status").GetString());
        Assert.Equal("released", (await topShown.ReadJsonAsync()).GetProperty("data").GetProperty("compliance_status").GetString());
        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
    }

    [Fact]
    public async Task Recall_ValidatesTheBody_AndNeedsThePermission()
    {
        var world = await factory.SeedInventoryWorldAsync("Recall");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var writer = await factory.AddWriterAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var writerClient = await factory.CreateBearerClientAsync(writer);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var foreign = await factory.SeedInventoryWorldAsync("Recall");
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);

        using var tooLong = await owner.PostAsJsonAsync($"{Root}/{stock.Lot}/recall", new { reason = new string('x', 1001) });
        using var typed = await owner.PostAsJsonAsync($"{Root}/{stock.Lot}/recall", new { quarantine = "maybe" });
        using var missing = await owner.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/recall", new { });
        using var writerReport = await writerClient.GetAtAsync($"{Root}/{stock.Lot}/recall");
        using var writerRecall = await writerClient.PostAsJsonAsync($"{Root}/{stock.Lot}/recall", new { });
        using var writerExport = await writerClient.GetAtAsync($"{Root}/{stock.Lot}/recall/export");
        using var deniedReport = await denied.GetAtAsync($"{Root}/{stock.Lot}/recall");
        using var anonymousReport = await anonymous.GetAtAsync($"{Root}/{stock.Lot}/recall");
        using var foreignReport = await stranger.GetAtAsync($"{Root}/{stock.Lot}/recall");
        using var foreignTrace = await stranger.GetAtAsync($"{Root}/{stock.Lot}/traceability");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, writerReport.StatusCode);
        Assert.Equal("inventory_lot_recall_denied", (await writerReport.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, writerRecall.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, writerExport.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedReport.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousReport.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignReport.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignTrace.StatusCode);
    }

    [Fact]
    public async Task RecallExport_DownloadsTheDossierAsCsv_AndRefusesPdf()
    {
        var world = await factory.SeedInventoryWorldAsync("Export");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var csv = await owner.GetAtAsync($"{Root}/{stock.Lot}/recall/export");
        using var explicitCsv = await owner.GetAtAsync($"{Root}/{stock.Lot}/recall/export?format=CSV");
        using var pdf = await owner.GetAtAsync($"{Root}/{stock.Lot}/recall/export?format=pdf");
        using var unknown = await owner.GetAtAsync($"{Root}/{Guid.NewGuid()}/recall/export");

        Assert.Equal(HttpStatusCode.OK, csv.StatusCode);
        Assert.Equal("text/csv", csv.Content.Headers.ContentType?.MediaType);
        Assert.Contains("recall-dossier-LOT-", csv.Content.Headers.ContentDisposition?.ToString(), StringComparison.Ordinal);
        var bytes = await csv.Content.ReadAsByteArrayAsync();
        Assert.Equal([0xEF, 0xBB, 0xBF], bytes[..3]);
        var text = Encoding.UTF8.GetString(bytes);
        Assert.Contains("\"REGULATORY RECALL DOSSIER\",LOT-", text, StringComparison.Ordinal);
        Assert.Contains("KPI SUMMARY", text, StringComparison.Ordinal);
        Assert.Contains("AFFECTED CUSTOMERS & DELIVERIES", text, StringComparison.Ordinal);
        Assert.Contains("WAREHOUSE STOCK BREAKDOWN", text, StringComparison.Ordinal);
        Assert.Contains(",500.0000,0.0000,500.0000", text, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, explicitCsv.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, pdf.StatusCode);
        Assert.Equal("inventory_pdf_unavailable", (await pdf.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    private static async Task<Guid> CreateLotAsync(HttpClient client, Guid item, string number, object? extra = null)
    {
        var body = new Dictionary<string, object?> { ["stock_item_id"] = item, ["lot_number"] = number };
        if (extra is not null)
        {
            foreach (var property in extra.GetType().GetProperties())
            {
                body[property.Name] = property.GetValue(extra);
            }
        }

        using var response = await client.PostAsJsonAsync(Root, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!);
    }

    private static async Task LinkAsync(HttpClient client, Guid lot, Guid component, object? extra)
    {
        var body = new Dictionary<string, object?> { ["component_lot_id"] = component };
        if (extra is not null)
        {
            foreach (var property in extra.GetType().GetProperties())
            {
                body[property.Name] = property.GetValue(extra);
            }
        }

        using var response = await client.PostAsJsonAsync($"{Root}/{lot}/components", body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private async Task<Guid> AddSupplierAsync(Guid tenant, string name) =>
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var contact = new Contact(ContactTypes.Supplier, "IT");
            contact.AssignTenant(tenant);
            contact.SetLegalProfile(null, name, null, null);
            _ = ctx.Contacts.Add(contact);
            _ = await ctx.SaveChangesAsync();
            return contact.Id;
        });

    private async Task<Guid> AddLotRowAsync(Guid tenant, Guid item, string number) =>
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var lot = new StockLot(item, number);
            lot.AssignTenant(tenant);
            _ = ctx.StockLots.Add(lot);
            _ = await ctx.SaveChangesAsync();
            return lot.Id;
        });

    private async Task AddRawLinkAsync(Guid tenant, Guid lot, Guid component) =>
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var link = new StockLotLink(lot, component);
            link.AssignTenant(tenant);
            _ = ctx.StockLotLinks.Add(link);
            return await ctx.SaveChangesAsync();
        });

    private async Task AddSerialAsync(Guid tenant, InventoryStockWorld stock, string number, bool restricted) =>
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var serial = new StockSerialNumber(stock.ItemA, number);
            serial.AssignTenant(tenant);
            serial.Place(StockSerialNumber.InStock, stock.Bin, stock.Lot);
            if (restricted)
            {
                serial.Restrict(StockLot.ComplianceBlocked, "damaged", null, DateTime.UtcNow);
            }

            _ = ctx.StockSerialNumbers.Add(serial);
            return await ctx.SaveChangesAsync();
        });

    private async Task AddIssueAsync(Guid tenant, InventoryStockWorld stock, decimal quantity) =>
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var movement = new StockMovement(null, StockMovement.Out, quantity);
            movement.AssignTenant(tenant);
            movement.AssignWarehouse(stock.Warehouse);
            movement.RecordDoubleEntry(stock.ItemA, stock.Bin, null, stock.Lot, "PCE", quantity * 2m, "PICK");
            movement.Execute("pick_list", null, null, DateTime.UtcNow);
            _ = ctx.StockMovements.Add(movement);
            return await ctx.SaveChangesAsync();
        });
}
