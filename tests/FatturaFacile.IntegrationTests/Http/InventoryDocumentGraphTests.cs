// <copyright file="InventoryDocumentGraphTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryDocumentGraphTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Serials = InventoryTestSupport.Root + "/serials";
    private const string Ddt = InventoryTestSupport.Root + "/traceability/ddt";

    [Fact]
    public async Task SerialGraph_ShowsTheLot_TheDeliveryNote_TheInvoiceAndTheCustomer()
    {
        var world = await factory.SeedInventoryWorldAsync("SerialGraph");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Buyer SA");
        var note = await factory.AddDeliveryNoteAsync(world.Tenant, customer, "DDT-G-1");
        var invoice = await factory.AddInvoiceAsync(world.Tenant, customer, "INV-G-1");
        var serial = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "SN-G-1", s =>
        {
            s.SetLot(stock.Lot);
            s.SetDocuments(note, invoice);
            s.SetCustomer(customer);
            s.SetWarranty(new DateOnly(2026, 3, 1), new DateOnly(2028, 3, 1));
        });
        _ = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "SN-G-2", s => s.SetLot(stock.Lot));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var both = await owner.GetAtAsync($"{Serials}/{serial}/graph");
        using var backward = await owner.GetAtAsync($"{Serials}/{serial}/graph?direction=backward");
        using var forward = await owner.GetAtAsync($"{Serials}/{serial}/graph?direction=forward");
        using var unknownDirection = await owner.GetAtAsync($"{Serials}/{serial}/graph?direction=sideways");

        Assert.Equal(HttpStatusCode.OK, both.StatusCode);
        var graph = await both.DataAsync();
        var root = graph.GetProperty("root");
        Assert.Equal((serial.ToString(), "serial:" + serial, "serial", "SN-G-1", "released"), (root.GetProperty("id").GetString(), root.GetProperty("node_id").GetString(), root.GetProperty("type").GetString(), root.GetProperty("label").GetString(), root.GetProperty("compliance_status").GetString()));
        Assert.Equal("both", graph.GetProperty("direction").GetString());
        var nodes = graph.GetProperty("nodes").EnumerateArray().ToDictionary(n => n.GetProperty("id").GetString()!);
        Assert.Equal(("root", 0), (nodes["serial:" + serial].GetProperty("direction").GetString(), nodes["serial:" + serial].GetProperty("level").GetInt32()));
        Assert.Equal(("upstream", -1, "raw_lot"), (nodes["lot:" + stock.Lot].GetProperty("direction").GetString(), nodes["lot:" + stock.Lot].GetProperty("level").GetInt32(), nodes["lot:" + stock.Lot].GetProperty("node_type").GetString()));
        Assert.Equal(("delivery_note", 1, "DDT-G-1"), (nodes["ddt:" + note].GetProperty("node_type").GetString(), nodes["ddt:" + note].GetProperty("level").GetInt32(), nodes["ddt:" + note].GetProperty("document_number").GetString()));
        Assert.Equal(("invoice", 2, "INV-G-1"), (nodes["invoice:" + invoice].GetProperty("node_type").GetString(), nodes["invoice:" + invoice].GetProperty("level").GetInt32(), nodes["invoice:" + invoice].GetProperty("document_number").GetString()));
        var buyer = nodes["customer:" + customer];
        Assert.Equal(("customer", 3, "Buyer SA", "Warranty until 2028-03-01"), (buyer.GetProperty("node_type").GetString(), buyer.GetProperty("level").GetInt32(), buyer.GetProperty("label").GetString(), buyer.GetProperty("sublabel").GetString()));
        var edges = graph.GetProperty("edges").EnumerateArray().Select(e => e.GetProperty("label").GetString()).ToList();
        Assert.Contains("Serialized Unit", edges);
        Assert.Contains("Shipped on DDT", edges);
        Assert.Contains("Billed", edges);
        Assert.Contains("Delivered", edges);
        var summary = graph.GetProperty("summary");
        Assert.Equal((1, 1, 1, 2), (summary.GetProperty("affected_ddts_count").GetInt32(), summary.GetProperty("affected_invoices_count").GetInt32(), summary.GetProperty("affected_customers_count").GetInt32(), summary.GetProperty("affected_serials_count").GetInt32()));
        Assert.Equal(3, summary.GetProperty("downstream_depth").GetInt32());
        Assert.Equal(1, summary.GetProperty("upstream_depth").GetInt32());

        var backNodes = (await backward.DataAsync()).GetProperty("nodes").EnumerateArray().Select(n => n.GetProperty("node_type").GetString()).ToList();
        Assert.DoesNotContain("delivery_note", backNodes);
        Assert.Contains("raw_lot", backNodes);
        var forwardNodes = (await forward.DataAsync()).GetProperty("nodes").EnumerateArray().Select(n => n.GetProperty("node_type").GetString()).ToList();
        Assert.Contains("delivery_note", forwardNodes);
        Assert.Equal("both", (await unknownDirection.DataAsync()).GetProperty("direction").GetString());
    }

    [Fact]
    public async Task SerialGraph_OfASerialWithoutLotOrDocuments_IsTheSerialAlone()
    {
        var world = await factory.SeedInventoryWorldAsync("SerialAlone");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var serial = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "SN-ALONE", s => s.SetCompliance("quarantine"));
        var halfway = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "SN-HALF", s => s.SetDocuments(Guid.NewGuid(), Guid.NewGuid()));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAtAsync($"{Serials}/{serial}/graph");
        using var orphan = await owner.GetAtAsync($"{Serials}/{halfway}/graph");

        var graph = await response.DataAsync();
        var node = Assert.Single(graph.GetProperty("nodes").EnumerateArray());
        Assert.Equal(("serial", "quarantine", true), (node.GetProperty("node_type").GetString(), node.GetProperty("compliance_status").GetString(), node.GetProperty("is_quarantined").GetBoolean()));
        Assert.Equal(0, graph.GetProperty("edges").GetArrayLength());
        Assert.Equal(1, graph.GetProperty("summary").GetProperty("blocked_or_quarantined_count").GetInt32());
        Assert.Single((await orphan.DataAsync()).GetProperty("nodes").EnumerateArray());
    }

    [Fact]
    public async Task SerialGraph_IsLimitedToTheTenantAndTheModule()
    {
        var world = await factory.SeedInventoryWorldAsync("SerialGraphAccess");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var serial = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "SN-ACCESS");
        var foreign = await factory.SeedInventoryWorldAsync("SerialGraphForeign");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);

        using var allowed = await reader.GetAtAsync($"{Serials}/{serial}/graph");
        using var forbidden = await denied.GetAtAsync($"{Serials}/{serial}/graph");
        using var hidden = await stranger.GetAtAsync($"{Serials}/{serial}/graph");
        using var missing = await reader.GetAtAsync($"{Serials}/{Guid.NewGuid()}/graph");

        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task SerialRecall_ReportsTheDeliveryAndTheReportOfTheLot()
    {
        var world = await factory.SeedInventoryWorldAsync("SerialRecall");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Recall Buyer SA", configure: c => c.SetChannels("buyer@example.test", null));
        var note = await factory.AddDeliveryNoteAsync(world.Tenant, customer, "DDT-R-1");
        var invoice = await factory.AddInvoiceAsync(world.Tenant, customer, "INV-R-1");
        var shipped = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "SN-R-1", s =>
        {
            s.SetLot(stock.Lot);
            s.SetDocuments(note, invoice);
            s.SetCustomer(customer);
            s.SetStatus("delivered");
        });
        var inStock = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "SN-R-2");
        var bare = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "SN-R-3", s => s.SetDocuments(note, null));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var shippedReport = await owner.GetAtAsync($"{Serials}/{shipped}/recall");
        using var stockReport = await owner.GetAtAsync($"{Serials}/{inStock}/recall");
        using var noInvoice = await owner.GetAtAsync($"{Serials}/{bare}/recall");

        var report = await shippedReport.DataAsync();
        Assert.Equal(("serial", "SN-R-1", "delivered", "released", 0m, 1m), (report.GetProperty("subject_type").GetString(), report.GetProperty("serial_number").GetString(), report.GetProperty("status").GetString(), report.GetProperty("compliance_status").GetString(), report.GetProperty("on_hand_quantity").GetDecimal(), report.GetProperty("delivered_quantity").GetDecimal()));
        var delivery = report.GetProperty("delivery");
        Assert.Equal((customer.ToString(), "Recall Buyer SA", "buyer@example.test", note.ToString(), "DDT-R-1", invoice.ToString(), "INV-R-1"), (delivery.GetProperty("customer_id").GetString(), delivery.GetProperty("customer_name").GetString(), delivery.GetProperty("customer_email").GetString(), delivery.GetProperty("ddt_id").GetString(), delivery.GetProperty("ddt_number").GetString(), delivery.GetProperty("invoice_id").GetString(), delivery.GetProperty("invoice_number").GetString()));
        Assert.Equal(stock.Lot.ToString(), report.GetProperty("lot_report").GetProperty("lot_id").GetString());
        var plain = await stockReport.DataAsync();
        Assert.Equal((1m, 0m, JsonValueKind.Null, JsonValueKind.Null), (plain.GetProperty("on_hand_quantity").GetDecimal(), plain.GetProperty("delivered_quantity").GetDecimal(), plain.GetProperty("delivery").ValueKind, plain.GetProperty("lot_report").ValueKind));
        var unbilled = (await noInvoice.DataAsync()).GetProperty("delivery");
        Assert.Equal((customer.ToString(), JsonValueKind.Null), (unbilled.GetProperty("customer_id").GetString(), unbilled.GetProperty("invoice_id").ValueKind));
    }

    [Fact]
    public async Task SerialRecall_NeedsThePermission_AndTheSerial()
    {
        var world = await factory.SeedInventoryWorldAsync("SerialRecallAccess");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var serial = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "SN-RA-1");
        var writer = await factory.AddWriterAsync(world.Tenant);
        var foreign = await factory.SeedInventoryWorldAsync("SerialRecallForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(writer);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);

        using var withoutPermission = await member.GetAtAsync($"{Serials}/{serial}/recall");
        using var noModule = await denied.GetAtAsync($"{Serials}/{serial}/recall");
        using var hidden = await stranger.GetAtAsync($"{Serials}/{serial}/recall");
        using var missing = await owner.GetAtAsync($"{Serials}/{Guid.NewGuid()}/recall");

        Assert.Equal(HttpStatusCode.Forbidden, withoutPermission.StatusCode);
        Assert.Equal("inventory_lot_recall_denied", (await withoutPermission.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, noModule.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task DeliveryNoteGraph_StartsFromTheLotOfTheShippedSerials()
    {
        var world = await factory.SeedInventoryWorldAsync("DdtGraph");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Ddt Buyer SA");
        var note = await factory.AddDeliveryNoteAsync(world.Tenant, customer, "DDT-D-1");
        _ = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "SN-D-2", s =>
        {
            s.SetLot(stock.Lot);
            s.SetDocuments(note, null);
        });
        _ = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "SN-D-1", s =>
        {
            s.SetLot(stock.Lot);
            s.SetDocuments(note, null);
        });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var backward = await owner.GetAtAsync($"{Ddt}/{note}/graph");
        using var both = await owner.GetAtAsync($"{Ddt}/{note}/graph?direction=both");

        var graph = await backward.DataAsync();
        var root = graph.GetProperty("root");
        Assert.Equal((note.ToString(), "ddt:" + note, "delivery_note", "DDT-D-1", "Ddt Buyer SA"), (root.GetProperty("id").GetString(), root.GetProperty("node_id").GetString(), root.GetProperty("type").GetString(), root.GetProperty("label").GetString(), root.GetProperty("item_name").GetString()));
        Assert.Equal("backward", graph.GetProperty("direction").GetString());
        Assert.Contains(graph.GetProperty("nodes").EnumerateArray(), n => string.Equals(n.GetProperty("id").GetString(), "lot:" + stock.Lot, StringComparison.Ordinal));
        Assert.DoesNotContain(graph.GetProperty("nodes").EnumerateArray(), n => string.Equals(n.GetProperty("node_type").GetString(), "serial", StringComparison.Ordinal));
        Assert.Equal((1, 1), (graph.GetProperty("summary").GetProperty("affected_customers_count").GetInt32(), graph.GetProperty("summary").GetProperty("affected_ddts_count").GetInt32()));
        var wide = await both.DataAsync();
        Assert.Equal("both", wide.GetProperty("direction").GetString());
        Assert.Equal(2, wide.GetProperty("nodes").EnumerateArray().Count(n => string.Equals(n.GetProperty("node_type").GetString(), "serial", StringComparison.Ordinal)));
    }

    [Fact]
    public async Task DeliveryNoteGraph_WithoutShippedLots_IsTheDeliveryNoteAlone_AndStaysInsideTheTenant()
    {
        var world = await factory.SeedInventoryWorldAsync("DdtAlone");
        var customer = await factory.AddContactAsync(world.Tenant, "Alone SA");
        var note = await factory.AddDeliveryNoteAsync(world.Tenant, customer, "DDT-A-1");
        var foreign = await factory.SeedInventoryWorldAsync("DdtForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);

        using var response = await owner.GetAtAsync($"{Ddt}/{note}/graph?direction=both");
        using var forbidden = await denied.GetAtAsync($"{Ddt}/{note}/graph");
        using var hidden = await stranger.GetAtAsync($"{Ddt}/{note}/graph");
        using var missing = await owner.GetAtAsync($"{Ddt}/{Guid.NewGuid()}/graph");

        var graph = await response.DataAsync();
        var node = Assert.Single(graph.GetProperty("nodes").EnumerateArray());
        Assert.Equal(("delivery_note", "root", "DDT-A-1", "both"), (node.GetProperty("node_type").GetString(), node.GetProperty("direction").GetString(), node.GetProperty("label").GetString(), graph.GetProperty("direction").GetString()));
        Assert.Equal(0, graph.GetProperty("edges").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }
}
