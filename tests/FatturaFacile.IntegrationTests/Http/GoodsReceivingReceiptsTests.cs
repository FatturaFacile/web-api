// <copyright file="GoodsReceivingReceiptsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.GoodsReceivingTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The goods receipt endpoints: create a draft against a purchase order, show it and list the receipts.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class GoodsReceivingReceiptsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static string Today => DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    [Fact]
    public async Task Store_CreatesADraftWithItsLinesAndTracking()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrStore");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m), (world.LotCatalog, 10m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = ReceiptBody(
            world,
            order,
            [
                new { purchase_order_line_id = lines[0], received_quantity = 4m, rejected_quantity = 1m, destination_location_id = world.Bin, notes = "Dock 1" },
                new
                {
                    purchase_order_line_id = lines[1],
                    received_quantity = 5m,
                    tracking = new[] { new { lot_number = " L-1 ", expiration_date = "2030-01-31", manufacturing_date = "2029-01-31", quantity = 5m, storage_location_id = world.Bin } },
                },
            ]);
        body["carrier_name"] = "DHL";
        body["tracking_number"] = "TRK-1";
        body["notes"] = "Handle with care";

        using var store = await client.PostAsJsonAsync(Root, body);
        var created = (await store.ReadJsonAsync()).GetProperty("data");
        var id = created.Id();
        using var show = await client.GetAtAsync($"{Root}/{id}");
        var shown = (await show.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, store.StatusCode);
        Assert.StartsWith("GRN-", created.GetProperty("receipt_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(("draft", "Receiving supplier", "Receiving warehouse", "DDT-1", "DHL", "TRK-1", 2, "intact", "Handle with care"), (created.GetProperty("status").GetString(), created.GetProperty("supplier_name").GetString(), created.GetProperty("warehouse_name").GetString(), created.GetProperty("supplier_ddt_number").GetString(), created.GetProperty("carrier_name").GetString(), created.GetProperty("tracking_number").GetString(), created.GetProperty("package_count").GetInt32(), created.GetProperty("package_condition").GetString(), created.GetProperty("notes").GetString()));
        Assert.StartsWith("PO-GR-", created.GetProperty("purchase_order_number").GetString(), StringComparison.Ordinal);
        Assert.Equal((2, false, 0), (created.GetProperty("lines_count").GetInt32(), created.GetProperty("has_quality_control").GetBoolean(), created.GetProperty("tolerance_warnings").GetArrayLength()));
        Assert.True(created.GetProperty("abilities").GetProperty("update").GetBoolean());
        Assert.True(created.GetProperty("abilities").GetProperty("post").GetBoolean());
        Assert.False(created.GetProperty("abilities").GetProperty("approve_tolerance").GetBoolean());

        var plain = created.GetProperty("lines")[0];
        Assert.Equal((10m, 0m, 4m, 3m, 0m, 1m, 7m, "within_tolerance", "B1", "Dock 1"), (plain.GetProperty("ordered_quantity").GetDecimal(), plain.GetProperty("previously_received_quantity").GetDecimal(), plain.GetProperty("received_quantity").GetDecimal(), plain.GetProperty("accepted_quantity").GetDecimal(), plain.GetProperty("quarantined_quantity").GetDecimal(), plain.GetProperty("rejected_quantity").GetDecimal(), plain.GetProperty("remaining_quantity").GetDecimal(), plain.GetProperty("tolerance_status").GetString(), plain.GetProperty("destination_location_code").GetString(), plain.GetProperty("notes").GetString()));
        Assert.StartsWith("PLAIN-", plain.GetProperty("item_sku").GetString(), StringComparison.Ordinal);
        Assert.Equal("Line 2", plain.GetProperty("description").GetString());
        Assert.Equal("PCE", plain.GetProperty("unit_of_measure").GetString());

        var lot = created.GetProperty("lines")[1];
        Assert.True(lot.GetProperty("tracking_requirements").GetProperty("lot_required").GetBoolean());
        var part = Assert.Single(lot.GetProperty("tracking").EnumerateArray());
        Assert.Equal(("L-1", "2030-01-31", "2029-01-31", 5m, "B1"), (part.GetProperty("lot_number").GetString(), part.GetProperty("expiration_date").GetString(), part.GetProperty("manufacturing_date").GetString(), part.GetProperty("quantity").GetDecimal(), part.GetProperty("storage_location_code").GetString()));

        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal((id, 2), (shown.Id(), shown.GetProperty("lines").GetArrayLength()));
    }

    [Fact]
    public async Task Index_FiltersAndPagesTheReceiptsWithoutTheirLines()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrIndex");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = ReceiptBody(world, order, [new { purchase_order_line_id = lines[0], received_quantity = 2m }], "wet");
        body["package_condition_notes"] = "Rain on the pallet";
        using var store = await client.PostAsJsonAsync(Root, body);
        var tomorrow = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var yesterday = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        async Task<int> CountAsync(string query)
        {
            using var response = await client.GetAtAsync(Root + query);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return (await response.ReadJsonAsync()).GetProperty("data").GetArrayLength();
        }

        using var all = await client.GetAtAsync(Root);
        var row = Assert.Single((await all.ReadJsonAsync()).GetProperty("data").EnumerateArray());

        Assert.Equal(HttpStatusCode.Created, store.StatusCode);
        Assert.False(row.TryGetProperty("lines", out _));
        Assert.Equal((1, "wet", "Rain on the pallet"), (row.GetProperty("lines_count").GetInt32(), row.GetProperty("package_condition").GetString(), row.GetProperty("package_condition_notes").GetString()));
        int[] expectedCounts = [1, 0, 1, 0, 1, 1, 0, 1, 0, 1, 0, 1, 0, 1, 1, 0, 0, 1, 1];
        int[] actualCounts = [
            await CountAsync("?status=draft"),
            await CountAsync("?status=posted"),
            await CountAsync("?receipt_number=grn"),
            await CountAsync("?receipt_number=zzz"),
            await CountAsync("?supplier_ddt_number=DDT"),
            await CountAsync("?po_number=PO-GR"),
            await CountAsync("?po_number=nope"),
            await CountAsync($"?supplier_id={world.Supplier}"),
            await CountAsync($"?supplier_id={Guid.NewGuid()}"),
            await CountAsync($"?warehouse_id={world.Warehouse}"),
            await CountAsync($"?warehouse_id={world.OtherWarehouse}"),
            await CountAsync("?package_condition=wet"),
            await CountAsync("?package_condition=intact"),
            await CountAsync($"?arrival_from={Today}"),
            await CountAsync($"?arrival_to={Today}"),
            await CountAsync($"?arrival_from={tomorrow}"),
            await CountAsync($"?arrival_to={yesterday}"),
            await CountAsync("?arrival_from=not-a-date"),
            await CountAsync("?per_page=1&page=1"),
        ];
        Assert.Equal(expectedCounts, actualCounts);
    }

    [Fact]
    public async Task Store_RejectsInvalidPayloadsWithTheirFieldErrors()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrInvalid");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        async Task<string[]> KeysAsync(object payload)
        {
            using var response = await client.PostAsJsonAsync(Root, payload);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            return await response.ErrorKeysAsync();
        }

        var empty = await KeysAsync(new { });
        var unknown = await KeysAsync(ReceiptBody(world, Guid.NewGuid(), [new { purchase_order_line_id = lines[0], received_quantity = 1m }]));
        var otherWarehouse = ReceiptBody(world, order, [new { purchase_order_line_id = lines[0], received_quantity = 1m }]);
        otherWarehouse["warehouse_id"] = Guid.NewGuid();
        var wetWithoutNotes = await KeysAsync(ReceiptBody(world, order, [new { purchase_order_line_id = lines[0], received_quantity = 1m }], "wet"));
        var badLine = await KeysAsync(ReceiptBody(world, order, [new { received_quantity = 0m, rejected_quantity = -1m, notes = new string('n', 2001), tracking = new[] { new { lot_number = new string('l', 81), quantity = 0m } } }]));
        var noLines = await KeysAsync(ReceiptBody(world, order, []));
        var badTypes = await KeysAsync(new { purchase_order_id = order, warehouse_id = world.Warehouse, supplier_ddt_number = 5, physical_arrival_date = "tomorrow", package_count = "many", package_condition = "intact", lines = "all" });
        var badCount = ReceiptBody(world, order, [new { purchase_order_line_id = lines[0], received_quantity = 1m }]);
        badCount["package_count"] = 100001;
        badCount["package_condition"] = "crushed";
        badCount["supplier_ddt_number"] = new string('d', 81);

        SequenceAssert.Equal(["lines", "package_condition", "package_count", "physical_arrival_date", "purchase_order_id", "supplier_ddt_number", "warehouse_id"], empty);
        SequenceAssert.Equal(["purchase_order_id"], unknown);
        SequenceAssert.Equal(["warehouse_id"], await KeysAsync(otherWarehouse));
        SequenceAssert.Equal(["package_condition_notes"], wetWithoutNotes);
        SequenceAssert.Equal(["lines.0.notes", "lines.0.purchase_order_line_id", "lines.0.received_quantity", "lines.0.rejected_quantity", "lines.0.tracking.0.lot_number", "lines.0.tracking.0.quantity"], badLine);
        SequenceAssert.Equal(["lines"], noLines);
        Assert.Contains("lines", badTypes);
        Assert.Contains("package_count", badTypes);
        Assert.Contains("physical_arrival_date", badTypes);
        SequenceAssert.Equal(["package_condition", "package_count", "supplier_ddt_number"], await KeysAsync(badCount));
    }

    [Fact]
    public async Task Store_AppliesTheOrderAndTheTrackingRules()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrRules");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m), (world.LotCatalog, 10m), (world.SerialCatalog, 10m), (world.ExpiryCatalog, 10m));
        var (draftOrder, draftLines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Draft, (world.PlainCatalog, 10m));
        var (otherOrder, otherLines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m));
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var known = new StockSerialNumber(world.SerialItem, "SN-KNOWN");
            known.AssignTenant(world.Tenant);
            _ = ctx.Set<StockSerialNumber>().Add(known);
            return await ctx.SaveChangesAsync();
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        async Task<(HttpStatusCode Status, string Code)> PostAsync(Guid purchaseOrder, params object[] receivedLines)
        {
            using var response = await client.PostAsJsonAsync(Root, ReceiptBody(world, purchaseOrder, receivedLines));
            return (response.StatusCode, response.IsSuccessStatusCode ? "ok" : await response.ProblemCodeAsync());
        }

        static object Serial(string? serialNumber, decimal quantity = 1m) => new { serial_number = serialNumber, quantity };

        var rows = new[]
        {
            await PostAsync(draftOrder, new { purchase_order_line_id = draftLines[0], received_quantity = 1m }),
            await PostAsync(order, new { purchase_order_line_id = otherLines[0], received_quantity = 1m }),
            await PostAsync(order, new { purchase_order_line_id = lines[0], received_quantity = 1m }, new { purchase_order_line_id = lines[0], received_quantity = 1m }),
            await PostAsync(order, new { purchase_order_line_id = lines[0], received_quantity = 2m, rejected_quantity = 3m }),
            await PostAsync(order, new { purchase_order_line_id = lines[0], received_quantity = 2m, destination_location_id = world.OtherBin }),
            await PostAsync(order, new { purchase_order_line_id = lines[1], received_quantity = 2m }),
            await PostAsync(order, new { purchase_order_line_id = lines[1], received_quantity = 2m, tracking = new[] { new { lot_number = "L", quantity = 1m } } }),
            await PostAsync(order, new { purchase_order_line_id = lines[1], received_quantity = 2m, tracking = new[] { new { lot_number = (string?)null, quantity = 2m } } }),
            await PostAsync(order, new { purchase_order_line_id = lines[2], received_quantity = 2m }),
            await PostAsync(order, new { purchase_order_line_id = lines[2], received_quantity = 2m, tracking = new[] { Serial(null), Serial("SN-1") } }),
            await PostAsync(order, new { purchase_order_line_id = lines[2], received_quantity = 2m, tracking = new[] { Serial("SN-1", 2m) } }),
            await PostAsync(order, new { purchase_order_line_id = lines[2], received_quantity = 2m, tracking = new[] { Serial("SN-1"), Serial("SN-1") } }),
            await PostAsync(order, new { purchase_order_line_id = lines[2], received_quantity = 2m, tracking = new[] { Serial("SN-KNOWN"), Serial("SN-2") } }),
            await PostAsync(order, new { purchase_order_line_id = lines[3], received_quantity = 2m }),
            await PostAsync(order, new { purchase_order_line_id = lines[3], received_quantity = 2m, tracking = new[] { new { quantity = 2m } } }),
            await PostAsync(order, new { purchase_order_line_id = lines[1], received_quantity = 2m, rejected_quantity = 2m, tracking = new[] { new { lot_number = "L", quantity = 2m } } }),
        };
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(
            new[]
            {
                (HttpStatusCode.Conflict, "po_not_receivable"),
                (HttpStatusCode.UnprocessableEntity, "line_not_in_order"),
                (HttpStatusCode.UnprocessableEntity, "line_duplicate"),
                (HttpStatusCode.UnprocessableEntity, "quantity_invalid"),
                (HttpStatusCode.UnprocessableEntity, "location_wrong_warehouse"),
                (HttpStatusCode.UnprocessableEntity, "lot_required"),
                (HttpStatusCode.UnprocessableEntity, "tracking_quantity_mismatch"),
                (HttpStatusCode.UnprocessableEntity, "lot_required"),
                (HttpStatusCode.UnprocessableEntity, "serial_required"),
                (HttpStatusCode.UnprocessableEntity, "serial_required"),
                (HttpStatusCode.UnprocessableEntity, "serial_quantity_must_be_one"),
                (HttpStatusCode.UnprocessableEntity, "serial_duplicate"),
                (HttpStatusCode.UnprocessableEntity, "serial_duplicate"),
                (HttpStatusCode.UnprocessableEntity, "expiry_required"),
                (HttpStatusCode.UnprocessableEntity, "expiry_required"),
                (HttpStatusCode.UnprocessableEntity, "tracking_quantity_mismatch"),
            },
            rows);
        Assert.Empty((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Store_ReceivesGoodsWithoutTrackingWhenNothingIsAccepted()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrZero");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.LotCatalog, 10m), (null, 5m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var store = await client.PostAsJsonAsync(Root, ReceiptBody(world, order, [new { purchase_order_line_id = lines[0], received_quantity = 2m, rejected_quantity = 2m }, new { purchase_order_line_id = lines[1], received_quantity = 5m, is_final_delivery = true }]));
        var created = (await store.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, store.StatusCode);
        var rejected = created.GetProperty("lines")[0];
        var service = created.GetProperty("lines")[1];
        Assert.Equal((0m, 2m), (rejected.GetProperty("accepted_quantity").GetDecimal(), rejected.GetProperty("rejected_quantity").GetDecimal()));
        Assert.Equal((JsonValueKind.Null, 5m, true), (service.GetProperty("item_id").ValueKind, service.GetProperty("accepted_quantity").GetDecimal(), service.GetProperty("is_final_delivery").GetBoolean()));
        Assert.False(service.GetProperty("tracking_requirements").GetProperty("lot_required").GetBoolean());
    }

    [Fact]
    public async Task Store_ComputesTheToleranceFromTheMostSpecificSetting()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrTolerance");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        async Task<JsonElement> ReceiveAsync(decimal quantity, bool final = false)
        {
            using var response = await client.PostAsJsonAsync(Root, ReceiptBody(world, order, [new { purchase_order_line_id = lines[0], received_quantity = quantity, is_final_delivery = final }]));
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            return (await response.ReadJsonAsync()).GetProperty("data");
        }

        var byDefault = await ReceiveAsync(11m);
        await factory.AddToleranceAsync(world.Tenant, "tenant", null, 2m, 3m, "block_require_buyer_approval");
        var tenant = await ReceiveAsync(11m);
        var tenantUnder = await ReceiveAsync(6m, final: true);
        await factory.AddToleranceAsync(world.Tenant, "supplier", world.Supplier, 20m, 0m, "warn");
        var supplier = await ReceiveAsync(11m);
        await factory.AddToleranceAsync(world.Tenant, "item", world.PlainItem, 30m, 0m, "block_require_buyer_approval");
        var item = await ReceiveAsync(14m);
        await factory.AddToleranceAsync(world.Tenant, "purchase_order_line", lines[0], 50m, 0m, "warn");
        var line = await ReceiveAsync(14m);

        static (string Status, decimal Variance, decimal Over, string Mode) Read(JsonElement receipt)
        {
            var row = receipt.GetProperty("lines")[0];
            return (row.GetProperty("tolerance_status").GetString()!, row.GetProperty("variance_pct").GetDecimal(), row.GetProperty("over_delivery_pct_applied").GetDecimal(), row.GetProperty("enforcement_mode").GetString()!);
        }

        Assert.Equal(("over_tolerance_warning", 10m, 0m, "warn"), Read(byDefault));
        Assert.Equal(("over_tolerance_blocked", 10m, 2m, "block_require_buyer_approval"), Read(tenant));
        Assert.Equal(("under_tolerance_blocked", -40m, 2m, "block_require_buyer_approval"), Read(tenantUnder));
        Assert.Equal(("within_tolerance", 10m, 20m, "warn"), Read(supplier));
        Assert.Equal(("over_tolerance_blocked", 40m, 30m, "block_require_buyer_approval"), Read(item));
        Assert.Equal(("within_tolerance", 40m, 50m, "warn"), Read(line));
        var warning = Assert.Single(tenant.GetProperty("tolerance_warnings").EnumerateArray());
        Assert.Equal(("over_tolerance_blocked", 10m, 2m), (warning.GetProperty("status").GetString(), warning.GetProperty("variance_pct").GetDecimal(), warning.GetProperty("allowed_pct").GetDecimal()));
        Assert.Equal(("under_tolerance_blocked", -40m, 3m), (tenantUnder.GetProperty("tolerance_warnings")[0].GetProperty("status").GetString(), tenantUnder.GetProperty("tolerance_warnings")[0].GetProperty("variance_pct").GetDecimal(), tenantUnder.GetProperty("tolerance_warnings")[0].GetProperty("allowed_pct").GetDecimal()));
        Assert.Equal(0, line.GetProperty("tolerance_warnings").GetArrayLength());
    }

    [Fact]
    public async Task Store_SendsTheGoodsToQuarantineWhenAProtocolRequiresAnInspection()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrQuality");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.LotCatalog, 10m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var receiptLine = new { purchase_order_line_id = lines[0], received_quantity = 5m, rejected_quantity = 1m, tracking = new[] { new { lot_number = "L1", quantity = 4m } } };

        async Task<JsonElement> ReceiveAsync()
        {
            using var response = await client.PostAsJsonAsync(Root, ReceiptBody(world, order, [receiptLine]));
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            return (await response.ReadJsonAsync()).GetProperty("data");
        }

        async Task SaveRuleAsync(string scope, Guid id, bool required)
        {
            using var response = await client.PutAsJsonAsync($"{Root}/qc-rules", new { scope_type = scope, scope_id = id, is_required = required });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        var none = await ReceiveAsync();
        await SaveRuleAsync("item_category", world.Category, required: true);
        var byCategory = await ReceiveAsync();
        await SaveRuleAsync("item", world.LotItem, required: false);
        var byItem = await ReceiveAsync();
        await SaveRuleAsync("item", world.LotItem, required: true);
        var forced = await ReceiveAsync();

        static (bool Required, string Status, decimal Accepted, decimal Quarantined) Read(JsonElement receipt)
        {
            var row = receipt.GetProperty("lines")[0];
            return (row.GetProperty("requires_quality_control").GetBoolean(), row.GetProperty("quality_status").GetString()!, row.GetProperty("accepted_quantity").GetDecimal(), row.GetProperty("quarantined_quantity").GetDecimal());
        }

        Assert.Equal((false, "not_required", 4m, 0m), Read(none));
        Assert.Equal((true, "pending_inspection", 0m, 4m), Read(byCategory));
        Assert.Equal((false, "not_required", 4m, 0m), Read(byItem));
        Assert.Equal((true, "pending_inspection", 0m, 4m), Read(forced));
        Assert.True(forced.GetProperty("has_quality_control").GetBoolean());
        Assert.False(none.GetProperty("has_quality_control").GetBoolean());
    }

    [Fact]
    public async Task Receipts_AreGuardedByTheModuleAccessAndTheTenant()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrAccess");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m));
        var foreignOwner = await factory.InGlobalScopeAsync(async ctx =>
        {
            var email = $"gr-foreign-{Guid.NewGuid():N}@api.test";
            var user = await TestData.AddUserAsync(ctx, email, activeTenantId: world.Foreign);
            _ = await TestData.AddMembershipAsync(ctx, world.Foreign, user.Id, FatturaFacile.Domain.Platform.TenantRoles.Owner);
            return email;
        });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignOwner);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var body = ReceiptBody(world, order, [new { purchase_order_line_id = lines[0], received_quantity = 1m }]);
        using var store = await owner.PostAsJsonAsync(Root, body);
        var id = (await store.ReadJsonAsync()).GetProperty("data").Id();

        using var anonymousList = await anonymous.GetAtAsync(Root);
        using var deniedList = await denied.GetAtAsync(Root);
        using var deniedShow = await denied.GetAtAsync($"{Root}/{id}");
        using var readerList = await reader.GetAtAsync(Root);
        using var readerShow = await reader.GetAtAsync($"{Root}/{id}");
        using var readerStore = await reader.PostAsJsonAsync(Root, body);
        using var foreignShow = await foreign.GetAtAsync($"{Root}/{id}");
        using var foreignList = await foreign.GetAtAsync(Root);
        using var foreignStore = await foreign.PostAsJsonAsync(Root, body);
        using var unknown = await owner.GetAtAsync($"{Root}/{Guid.NewGuid()}");

        HttpStatusCode[] expectedStatuses = [HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.Forbidden, HttpStatusCode.NotFound, HttpStatusCode.OK, HttpStatusCode.UnprocessableEntity, HttpStatusCode.NotFound];
        HttpStatusCode[] actualStatuses = [anonymousList.StatusCode, deniedList.StatusCode, deniedShow.StatusCode, readerList.StatusCode, readerShow.StatusCode, readerStore.StatusCode, foreignShow.StatusCode, foreignList.StatusCode, foreignStore.StatusCode, unknown.StatusCode];
        Assert.Equal(expectedStatuses, actualStatuses);
        Assert.Empty((await foreignList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal("receipt_not_found", await unknown.ProblemCodeAsync());
    }
}
