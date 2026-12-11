// <copyright file="GoodsReceivingLookupsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.GoodsReceivingTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The lookups of the receiving workbench: warehouses, storage locations, suppliers, items and receivable purchase orders.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class GoodsReceivingLookupsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Warehouses_ListTheActiveWarehousesByCode()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrWarehouses");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{Root}/lookups/warehouses");
        var rows = Rows(await response.ReadJsonAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        SequenceAssert.Equal(["Other warehouse", "Receiving warehouse"], rows.Select(r => r.GetProperty("name").GetString()).Order(StringComparer.Ordinal).ToArray());
        Assert.All(rows, r => Assert.False(string.IsNullOrEmpty(r.GetProperty("code").GetString())));
    }

    [Fact]
    public async Task Locations_ListTheBinsOfAWarehouseWithTheirQuarantineFlag()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrLocations");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var main = await client.GetAtAsync($"{Root}/lookups/locations?warehouse_id={world.Warehouse}");
        using var other = await client.GetAtAsync($"{Root}/lookups/locations?warehouse_id={world.OtherWarehouse}");
        using var missing = await client.GetAtAsync($"{Root}/lookups/locations");
        using var invalid = await client.GetAtAsync($"{Root}/lookups/locations?warehouse_id=nope");
        var rows = Rows(await main.ReadJsonAsync());

        SequenceAssert.Equal(["B1", "Q1"], rows.Select(r => r.GetProperty("code").GetString()).ToArray());
        Assert.Equal(("Z1-A1-R1-B1", "storage", false), (rows[0].GetProperty("path").GetString(), rows[0].GetProperty("zone_type").GetString(), rows[0].GetProperty("is_quarantine").GetBoolean()));
        Assert.Equal(("QZ-A1-R1-Q1", "quarantine", true), (rows[1].GetProperty("path").GetString(), rows[1].GetProperty("zone_type").GetString(), rows[1].GetProperty("is_quarantine").GetBoolean()));
        SequenceAssert.Equal(["B9"], Rows(await other.ReadJsonAsync()).Select(r => r.GetProperty("code").GetString()).ToArray());
        Assert.Empty(Rows(await missing.ReadJsonAsync()));
        Assert.Empty(Rows(await invalid.ReadJsonAsync()));
    }

    [Fact]
    public async Task Suppliers_AreFoundByNameOrCode()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrSuppliers");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var all = await client.GetAtAsync($"{Root}/lookups/suppliers");
        var first = Rows(await all.ReadJsonAsync()).Single();
        var code = first.GetProperty("code").GetString()!;
        using var byName = await client.GetAtAsync($"{Root}/lookups/suppliers?q=RECEIVING");
        using var byCode = await client.GetAtAsync($"{Root}/lookups/suppliers?q={code.ToLowerInvariant()}");
        using var none = await client.GetAtAsync($"{Root}/lookups/suppliers?q=zzz");

        Assert.Equal((world.Supplier.ToString(), "Receiving supplier"), (first.GetProperty("id").GetString(), first.GetProperty("name").GetString()));
        Assert.Single(Rows(await byName.ReadJsonAsync()));
        Assert.Single(Rows(await byCode.ReadJsonAsync()));
        Assert.Empty(Rows(await none.ReadJsonAsync()));
    }

    [Fact]
    public async Task Items_AreFoundBySkuNameOrBarcode()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrItems");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var all = await client.GetAtAsync($"{Root}/lookups/items");
        var rows = Rows(await all.ReadJsonAsync());
        var lot = rows.Single(r => string.Equals(r.GetProperty("name").GetString(), "Lot item", StringComparison.Ordinal));
        var barcode = lot.GetProperty("barcode").GetString()!;
        using var bySku = await client.GetAtAsync($"{Root}/lookups/items?q=lot-");
        using var byName = await client.GetAtAsync($"{Root}/lookups/items?q=serial");
        using var byBarcode = await client.GetAtAsync($"{Root}/lookups/items?q={barcode}");
        using var none = await client.GetAtAsync($"{Root}/lookups/items?q=zzz");

        Assert.Equal(4, rows.Length);
        SequenceAssert.Equal(["Lot item"], Rows(await bySku.ReadJsonAsync()).Select(r => r.GetProperty("name").GetString()).ToArray());
        SequenceAssert.Equal(["Serial item"], Rows(await byName.ReadJsonAsync()).Select(r => r.GetProperty("name").GetString()).ToArray());
        SequenceAssert.Equal(["Lot item"], Rows(await byBarcode.ReadJsonAsync()).Select(r => r.GetProperty("name").GetString()).ToArray());
        Assert.Empty(Rows(await none.ReadJsonAsync()));
    }

    [Fact]
    public async Task PoLookup_FindsReceivableOrdersWithTheirOpenLines()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrPoLookup");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m), (world.LotCatalog, 4m), (null, 2m));
        var (draft, _) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Draft, (world.PlainCatalog, 1m));
        await factory.AddToleranceAsync(world.Tenant, "item", world.LotItem, 7m, 3m, "block_require_buyer_approval");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var all = await client.GetAtAsync($"{Root}/po-lookup");
        var found = Rows(await all.ReadJsonAsync());
        var po = found.Single(r => string.Equals(r.GetProperty("purchase_order_id").GetString(), order.ToString(), StringComparison.Ordinal));
        var number = po.GetProperty("po_number").GetString()!;
        var sku = po.GetProperty("lines")[0].GetProperty("sku").GetString()!;
        var barcode = po.GetProperty("lines")[0].GetProperty("barcode").GetString()!;

        async Task<int> CountAsync(string query)
        {
            using var response = await client.GetAtAsync($"{Root}/po-lookup{query}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return Rows(await response.ReadJsonAsync()).Count(r => string.Equals(r.GetProperty("purchase_order_id").GetString(), order.ToString(), StringComparison.Ordinal));
        }

        Assert.DoesNotContain(found, r => string.Equals(r.GetProperty("purchase_order_id").GetString(), draft.ToString(), StringComparison.Ordinal));
        Assert.Equal(("Receiving supplier", "sent"), (po.GetProperty("supplier_name").GetString(), po.GetProperty("status").GetString()));
        Assert.Equal(3, po.GetProperty("lines").GetArrayLength());
        var plain = po.GetProperty("lines")[0];
        var lot = po.GetProperty("lines")[1];
        var service = po.GetProperty("lines")[2];
        Assert.Equal((lines[0].ToString(), 10m, 0m, 10m, false), (plain.GetProperty("purchase_order_line_id").GetString(), plain.GetProperty("ordered_quantity").GetDecimal(), plain.GetProperty("received_quantity").GetDecimal(), plain.GetProperty("remaining_quantity").GetDecimal(), plain.GetProperty("requires_quality_control").GetBoolean()));
        Assert.Equal((7m, 3m, "block_require_buyer_approval", true), (lot.GetProperty("over_delivery_tolerance_pct").GetDecimal(), lot.GetProperty("under_delivery_tolerance_pct").GetDecimal(), lot.GetProperty("enforcement_mode").GetString(), lot.GetProperty("tracking_requirements").GetProperty("lot_required").GetBoolean()));
        Assert.Equal(JsonValueKind.Null, service.GetProperty("item_id").ValueKind);
        int[] expectedCounts = [1, 1, 1, 1, 0, 1, 1, 1, 0];
        int[] actualCounts = [
            await CountAsync($"?q={number}"),
            await CountAsync($"?q={number.ToLowerInvariant()}"),
            await CountAsync("?q=receiving"),
            await CountAsync($"?q={sku}"),
            await CountAsync("?q=zzz-nothing"),
            await CountAsync($"?barcode={number}"),
            await CountAsync($"?barcode=DDT-{number}-X"),
            await CountAsync($"?barcode={barcode}"),
            await CountAsync($"?q={number}&supplier_id={Guid.NewGuid()}"),
        ];
        Assert.Equal(expectedCounts, actualCounts);
        Assert.Equal(1, await CountAsync($"?supplier_id={world.Supplier}"));
    }

    [Fact]
    public async Task Lookups_AreGuardedByTheModuleAccess()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrLookupAccess");
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        string[] paths = ["lookups/warehouses", "lookups/locations", "lookups/suppliers", "lookups/items", "po-lookup"];

        var statuses = new List<HttpStatusCode>();
        foreach (var path in paths)
        {
            using var anonymousResponse = await anonymous.GetAtAsync($"{Root}/{path}");
            using var deniedResponse = await denied.GetAtAsync($"{Root}/{path}");
            using var readerResponse = await reader.GetAtAsync($"{Root}/{path}");
            statuses.AddRange([anonymousResponse.StatusCode, deniedResponse.StatusCode, readerResponse.StatusCode]);
        }

        HttpStatusCode[] expected = [.. paths.SelectMany(_ => new[] { HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden, HttpStatusCode.OK })];
        HttpStatusCode[] actual = [.. statuses];
        Assert.Equal(expected, actual);
    }

    private static JsonElement[] Rows(JsonElement body) => [.. body.GetProperty("data").EnumerateArray()];
}
