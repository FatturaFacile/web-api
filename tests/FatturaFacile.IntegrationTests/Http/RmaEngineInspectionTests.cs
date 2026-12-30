// <copyright file="RmaEngineInspectionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.RmaEngineSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The receipt and the inspection of a return of the RMA engine, with the stock they book and the documents they link.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class RmaEngineInspectionTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Receipt_ThenInspection_BooksEachDispositionAndLinksTheMovements()
    {
        var world = await factory.SeedReturnsWorldAsync("EngInspect");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);
        var item = await factory.AddStockedProductAsync(world, warehouse);
        _ = await factory.AddBinAsync(world.Tenant, warehouse, "quarantine", "quarantine");
        _ = await factory.AddBinAsync(world.Tenant, warehouse, "scrap_expired", "storage");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (id, lines) = await OpenAsync(client, world, 3);

        using var early = await client.PostAsJsonAsync($"{EngineRmas}/{id}/receive-inspect", new { });
        _ = await client.DoEngineAsync(id, "approve", new { warehouse_id = warehouse, generate_label = false });
        using var foreign = await client.PostAsJsonAsync($"{EngineRmas}/{id}/receive-inspect", new { lines = new[] { new { line_id = Guid.NewGuid() } } });
        using var tooMuch = await client.PostAsJsonAsync($"{EngineRmas}/{id}/receive-inspect", new { lines = new[] { new { line_id = lines[0], received_qty = 2 } } });
        using var nothing = await client.PostAsJsonAsync($"{EngineRmas}/{id}/receive-inspect", new { lines = lines.Select(l => new { line_id = l, received_qty = 0 }).ToArray() });
        using var invalid = await client.PostAsJsonAsync($"{EngineRmas}/{id}/receive-inspect", new { source = "fax", lines = new[] { new { line_id = lines[0], disposition = "burn" } } });
        using var unknownWarehouse = await client.PostAsJsonAsync($"{EngineRmas}/{id}/receive-inspect", new { warehouse_id = Guid.NewGuid() });

        var received = await client.DoEngineAsync(id, "receive-inspect", new { source = "wms" });
        using var noDisposition = await client.PostAsJsonAsync($"{EngineRmas}/{id}/receive-inspect", new { lines = new[] { new { line_id = lines[0], disposition = "restock_sellable" } } });
        var inspected = await client.DoEngineAsync(id, "receive-inspect", new
        {
            lines = new[]
            {
                new { line_id = lines[0], disposition = "restock_sellable", notes = "Box ok" },
                new { line_id = lines[1], disposition = "quarantine_repair", notes = "Repair" },
                new { line_id = lines[2], disposition = "scrap_write_off", notes = "Crushed" },
            },
        });
        var again = await client.DoEngineAsync(id, "receive-inspect", new { });

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "status", "rma_engine_inspect_not_receivable"), (early.StatusCode, string.Join(',', await early.ErrorKeysAsync()), await early.ProblemCodeAsync()));
        Assert.Equal(("lines", "rma_engine_inspect_line_not_of_rma"), (string.Join(',', await foreign.ErrorKeysAsync()), await foreign.ProblemCodeAsync()));
        Assert.Equal(("lines", "rma_engine_inspect_received_exceeds"), (string.Join(',', await tooMuch.ErrorKeysAsync()), await tooMuch.ProblemCodeAsync()));
        Assert.Equal(("lines", "rma_engine_inspect_nothing_received"), (string.Join(',', await nothing.ErrorKeysAsync()), await nothing.ProblemCodeAsync()));
        Assert.Equal(["lines.0.disposition", "source"], await invalid.ErrorKeysAsync());
        Assert.Equal(("warehouse_id", "rma_engine_warehouse_unknown"), (string.Join(',', await unknownWarehouse.ErrorKeysAsync()), await unknownWarehouse.ProblemCodeAsync()));
        Assert.Equal("received", received.GetProperty("status").GetString());
        Assert.Equal([1m, 1m, 1m], [.. received.GetProperty("lines").EnumerateArray().Select(l => l.GetProperty("received_qty").AsDecimal())]);
        Assert.Equal(("lines", "rma_engine_inspect_disposition_required"), (string.Join(',', await noDisposition.ErrorKeysAsync()), await noDisposition.ProblemCodeAsync()));
        Assert.Equal("inspected", inspected.GetProperty("status").GetString());
        Assert.Equal(["restock_sellable", "quarantine_repair", "scrap_write_off"], [.. inspected.GetProperty("lines").EnumerateArray().Select(l => l.GetProperty("inspection_disposition").GetString()!)]);
        Assert.Equal("Box ok", inspected.GetProperty("lines")[0].GetProperty("inspection_notes").GetString());
        Assert.All(inspected.GetProperty("lines").EnumerateArray(), l => Assert.Equal(JsonValueKind.String, l.GetProperty("disposition_warehouse_id").ValueKind));
        Assert.Equal(3, inspected.GetProperty("documents").EnumerateArray().Count(d => string.Equals(d.GetProperty("document_type").GetString(), "stock_movement", StringComparison.Ordinal)));
        Assert.Equal(["requested", "approved", "received", "inspected"], [.. inspected.GetProperty("history").EnumerateArray().Select(h => h.GetProperty("to_status").GetString()!)]);
        Assert.Equal("wms", inspected.GetProperty("history")[2].GetProperty("metadata").GetProperty("source").GetString());
        Assert.Equal("inspected", again.GetProperty("status").GetString());
        Assert.Equal(2m, await OnHandAsync(item));
    }

    [Fact]
    public async Task Receipt_AndInspectionInOneCall_DraftsTheSupplierReturnOfTheGoodsForTheSupplier()
    {
        var world = await factory.SeedReturnsWorldAsync("EngSupplier");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);
        _ = await factory.AddStockedProductAsync(world, warehouse);
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (id, lines) = await OpenAsync(client, world, 1);
        _ = await client.DoEngineAsync(id, "approve", new { warehouse_id = warehouse, generate_label = false });

        using var noSupplier = await client.PostAsJsonAsync($"{EngineRmas}/{id}/receive-inspect", new { lines = new[] { new { line_id = lines[0], disposition = "return_to_supplier" } } });
        using var unknownSupplier = await client.PostAsJsonAsync($"{EngineRmas}/{id}/receive-inspect", new { lines = new[] { new { line_id = lines[0], disposition = "return_to_supplier", supplier_id = Guid.NewGuid() } } });
        var inspected = await client.DoEngineAsync(id, "receive-inspect", new
        {
            lines = new[]
            {
                new
                {
                    line_id = lines[0],
                    disposition = "return_to_supplier",
                    supplier_id = supplier,
                    photos = new[] { new { path = "rma/x/p.jpg", name = "p.jpg", kind = "warehouse" } },
                },
            },
        });

        Assert.Equal(("lines", "rma_engine_inspect_supplier_required"), (string.Join(',', await noSupplier.ErrorKeysAsync()), await noSupplier.ProblemCodeAsync()));
        Assert.Equal("rma_engine_inspect_supplier_required", await unknownSupplier.ProblemCodeAsync());
        Assert.Equal("inspected", inspected.GetProperty("status").GetString());
        var line = inspected.GetProperty("lines")[0];
        Assert.Equal((supplier.ToString(), "return_to_supplier", "p.jpg"), (line.GetProperty("supplier_id").GetString(), line.GetProperty("inspection_disposition").GetString(), line.GetProperty("photo_attachments")[0].GetProperty("name").GetString()));
        var document = inspected.GetProperty("documents").EnumerateArray().Single(d => string.Equals(d.GetProperty("document_type").GetString(), "supplier_return", StringComparison.Ordinal));
        Assert.StartsWith("RTV-", document.GetProperty("reference").GetString(), StringComparison.Ordinal);
        Assert.Equal(supplier.ToString(), document.GetProperty("meta").GetProperty("supplier_id").GetString());
        using var returns = await client.GetAtAsync($"/api/v1/returns/supplier-returns/{document.GetProperty("document_id").GetString()}");
        Assert.Equal(HttpStatusCode.OK, returns.StatusCode);
    }

    [Fact]
    public async Task Inspection_NeedsAWarehouseAndLeavesAReadOnlyMemberOut()
    {
        var world = await factory.SeedReturnsWorldAsync("EngNoWarehouse");
        var denied = await factory.AddEngineDeniedAsync(world);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (id, lines) = await OpenAsync(client, world, 1);
        _ = await client.DoEngineAsync(id, "approve", new { generate_label = false });
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var blocked = await factory.CreateBearerClientAsync(denied);

        _ = await client.DoEngineAsync(id, "receive-inspect", new { });
        using var noWarehouse = await client.PostAsJsonAsync($"{EngineRmas}/{id}/receive-inspect", new { lines = new[] { new { line_id = lines[0], disposition = "restock_sellable" } } });
        using var readerWrite = await reader.PostAsJsonAsync($"{EngineRmas}/{id}/receive-inspect", new { });
        using var deniedWrite = await blocked.PostAsJsonAsync($"{EngineRmas}/{id}/receive-inspect", new { });
        using var missing = await client.PostAsJsonAsync($"{EngineRmas}/{Guid.NewGuid()}/receive-inspect", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noWarehouse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedWrite.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    private static async Task<(string Id, string[] Lines)> OpenAsync(HttpClient client, ReturnsWorld world, int lines, string reason = "defective")
    {
        var sale = await client.SellAsync(world, 5);
        using var response = await client.PostAsJsonAsync(EngineRmas, new
        {
            customer_id = world.Customer,
            return_channel = "portal",
            source_type = "invoice",
            source_id = sale.Invoice,
            lines = Enumerable.Range(0, lines).Select(_ => new { source_line_id = sale.Item, requested_qty = 1, return_reason_code = reason }).ToArray(),
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var rma = (await response.ReadJsonAsync()).GetProperty("data").Clone();
        return (rma.Id(), rma.EngineLineIds());
    }

    private Task<decimal> OnHandAsync(Guid stockItem) =>
        factory.InGlobalScopeAsync(async ctx => (await ctx.StockQuants.IgnoreQueryFilters().Where(q => q.StockItemId == stockItem).ToListAsync()).Sum(q => q.QuantityOnHand));
}
