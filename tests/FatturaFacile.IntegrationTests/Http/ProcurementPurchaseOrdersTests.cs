// <copyright file="ProcurementPurchaseOrdersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementAgreementsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

#pragma warning disable SA1312, IDE0059 // Deconstructed tuple elements keep the names of the recorded values.

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementPurchaseOrdersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Create_ReturnsADraftOrderWithItsLinesAndTotals()
    {
        var world = await factory.SeedProcurementWorldAsync("PoCreate");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrdersRoot, ValidOrderBody(supplier));
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.Matches(@"^PO-\d{4}-\d{4}$", data.GetProperty("po_number").GetString());
        Assert.Equal(("draft", "standard", "EUR", "1.000000", false), (data.GetProperty("status").GetString(), data.GetProperty("order_type").GetString(), data.GetProperty("currency").GetString(), data.GetProperty("exchange_rate").GetString(), data.GetProperty("is_locked").GetBoolean()));
        Assert.Equal(("100.00", "10.00", "110.00"), (data.GetProperty("net_amount").GetString(), data.GetProperty("tax_amount").GetString(), data.GetProperty("total_amount").GetString()));
        Assert.Equal(supplier.ToString(), data.GetProperty("supplier").GetProperty("id").GetString());
    }

    [Fact]
    public async Task Create_StoresTheLineWithItsQuantitiesAndAmounts()
    {
        var world = await factory.SeedProcurementWorldAsync("PoLine");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrdersRoot, ValidOrderBody(supplier));
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var line = Assert.Single(data.GetProperty("lines").EnumerateArray());
        var stored = await factory.OrderLinesAsync(Guid.Parse(data.Id()));

        Assert.Equal((1, "Bolts", "PCE", "10.0000", "10.0000"), (line.GetProperty("line_number").GetInt32(), line.GetProperty("description").GetString(), line.GetProperty("uom").GetString(), line.GetProperty("quantity_ordered").GetString(), line.GetProperty("unit_price").GetString()));
        Assert.Equal(("10.00", "100.00", "10.00", "110.00"), (line.GetProperty("tax_rate").GetString(), line.GetProperty("line_net_amount").GetString(), line.GetProperty("line_tax_amount").GetString(), line.GetProperty("line_total_amount").GetString()));
        Assert.Equal((1, "Bolts", 10m, 100m), Assert.Single(stored));
        Assert.Equal(0, data.GetProperty("receipts").GetArrayLength());
        Assert.Equal(0, data.GetProperty("source_requisition_links").GetArrayLength());
    }

    [Fact]
    public async Task Create_StoresTheRequestedTermsAndTheExchangeRate()
    {
        var world = await factory.SeedProcurementWorldAsync("PoTerms");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new
        {
            supplier_id = supplier,
            order_date = DateText(0),
            expected_delivery_date = DateText(15),
            order_type = "subcontract",
            currency = "chf",
            exchange_rate = 1.1m,
            exchange_rate_date = DateText(-1),
            exchange_rate_source = "manual",
            payment_terms_code = "NET30",
            incoterms = "EXW",
            shipping_address = new { city = "Zurich", street = "Main 1" },
            notes = "Handle with care",
            lines = new[] { new { description = "Crates", quantity_ordered = 2, unit_price = 5 } },
        };

        using var response = await http.PostAsJsonAsync(OrdersRoot, body);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("subcontract", "CHF", "1.100000", "manual", "NET30", "EXW"), (data.GetProperty("order_type").GetString(), data.GetProperty("currency").GetString(), data.GetProperty("exchange_rate").GetString(), data.GetProperty("exchange_rate_source").GetString(), data.GetProperty("payment_terms_code").GetString(), data.GetProperty("incoterms").GetString()));
        Assert.Equal((DateText(15), DateText(-1), "Handle with care"), (data.GetProperty("expected_delivery_date").GetString(), data.GetProperty("exchange_rate_date").GetString(), data.GetProperty("notes").GetString()));
        Assert.Equal("Zurich", data.GetProperty("shipping_address").GetProperty("city").GetString());
    }

    [Fact]
    public async Task Create_TakesTheTermsOfTheSupplierWhenTheRequestSendsNone()
    {
        var world = await factory.SeedProcurementWorldAsync("PoDefaults");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1", configure: s => s.SetCommercialTerms("EUR", "NET60", "DAP", 0m, "A"));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrdersRoot, ValidOrderBody(supplier));
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(("NET60", "DAP", 0), (data.GetProperty("payment_terms_code").GetString(), data.GetProperty("incoterms").GetString(), data.GetProperty("shipping_address").GetArrayLength()));
    }

    [Fact]
    public async Task Create_KeepsAShippingAddressSentAsAList()
    {
        var world = await factory.SeedProcurementWorldAsync("PoAddressList");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { supplier_id = supplier, order_date = DateText(0), expected_delivery_date = DateText(1), shipping_address = new[] { new { city = "Bern" } }, lines = new[] { new { description = "X", quantity_ordered = 1, unit_price = 1 } } };

        using var response = await http.PostAsJsonAsync(OrdersRoot, body);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Bern", Assert.Single(data.GetProperty("shipping_address").EnumerateArray()).GetProperty("city").GetString());
    }

    [Fact]
    public async Task Create_NumbersTheOrdersOnTheirOwnSeries()
    {
        var world = await factory.SeedProcurementWorldAsync("PoNumbers");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await http.CreateProcurementOrderAsync(ValidOrderBody(supplier));
        var second = await http.CreateProcurementOrderAsync(ValidOrderBody(supplier));
        var one = await http.ReadDataAsync($"{OrdersRoot}/{first}");
        var two = await http.ReadDataAsync($"{OrdersRoot}/{second}");

        var year = DateTime.UtcNow.Year.ToString(CultureInfo.InvariantCulture);
        Assert.Equal(($"PO-{year}-0001", $"PO-{year}-0002"), (one.GetProperty("po_number").GetString(), two.GetProperty("po_number").GetString()));
    }

    [Fact]
    public async Task Create_StampsTheCreatorOfTheOrder()
    {
        var world = await factory.SeedProcurementWorldAsync("PoCreator");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var id = await http.CreateProcurementOrderAsync(ValidOrderBody(supplier));
        var (Status, IsLocked, Total, CreatedBy) = await factory.OrderStateAsync(id);

        Assert.NotNull(CreatedBy);
        Assert.Equal((PurchaseOrderStatus.Draft, false), (Status, IsLocked));
    }

    [Fact]
    public async Task Create_RejectsAMissingOrMalformedBodyWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("PoBody");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await http.PostAsJsonAsync(OrdersRoot, new { });
        using var array = await http.PostAsJsonAsync(OrdersRoot, new[] { 1, 2 });
        using var malformed = await http.PostAsync(new Uri(OrdersRoot, UriKind.Relative), new StringContent("{ not json", Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, array.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
        Assert.Equal(["expected_delivery_date", "lines", "order_date", "supplier_id"], await empty.ErrorKeysAsync());
    }

    [Fact]
    public async Task Create_RejectsInvalidHeaderFieldsWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("PoHeader");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var lines = new[] { new { description = "X", quantity_ordered = 1, unit_price = 1 } };

        using var unknownSupplier = await http.PostAsJsonAsync(OrdersRoot, new { supplier_id = Guid.NewGuid(), order_date = DateText(0), expected_delivery_date = DateText(1), lines });
        using var poNumber = await http.PostAsJsonAsync(OrdersRoot, new { supplier_id = supplier, po_number = "PO-X", order_date = DateText(0), expected_delivery_date = DateText(1), lines });
        using var orderType = await http.PostAsJsonAsync(OrdersRoot, new { supplier_id = supplier, order_type = "bogus", order_date = DateText(0), expected_delivery_date = DateText(1), lines });
        using var reversed = await http.PostAsJsonAsync(OrdersRoot, new { supplier_id = supplier, order_date = DateText(5), expected_delivery_date = DateText(1), lines });
        using var currency = await http.PostAsJsonAsync(OrdersRoot, new { supplier_id = supplier, currency = "EU", order_date = DateText(0), expected_delivery_date = DateText(1), lines });
        using var rate = await http.PostAsJsonAsync(OrdersRoot, new { supplier_id = supplier, exchange_rate = 0, exchange_rate_source = "guess", order_date = DateText(0), expected_delivery_date = DateText(1), lines });
        using var decimals = await http.PostAsJsonAsync(OrdersRoot, new { supplier_id = supplier, exchange_rate = 1.1234567m, order_date = DateText(0), expected_delivery_date = DateText(1), lines });
        using var terms = await http.PostAsJsonAsync(OrdersRoot, new { supplier_id = supplier, incoterms = "ZZZ", payment_terms_code = new string('N', 51), notes = new string('n', 2001), order_date = DateText(0), expected_delivery_date = DateText(1), lines });
        using var contract = await http.PostAsJsonAsync(OrdersRoot, new { supplier_id = supplier, supplier_contract_id = Guid.NewGuid(), purchase_requisition_id = Guid.NewGuid(), order_date = DateText(0), expected_delivery_date = DateText(1), lines });

        Assert.Equal(["supplier_id"], await unknownSupplier.ErrorKeysAsync());
        Assert.Equal(["po_number"], await poNumber.ErrorKeysAsync());
        Assert.Equal(["order_type"], await orderType.ErrorKeysAsync());
        Assert.Equal(["expected_delivery_date"], await reversed.ErrorKeysAsync());
        Assert.Equal(["currency"], await currency.ErrorKeysAsync());
        Assert.Equal(["exchange_rate", "exchange_rate_source"], await rate.ErrorKeysAsync());
        Assert.Equal(["exchange_rate"], await decimals.ErrorKeysAsync());
        Assert.Equal(["incoterms", "notes", "payment_terms_code"], await terms.ErrorKeysAsync());
        Assert.Equal(["purchase_requisition_id", "supplier_contract_id"], await contract.ErrorKeysAsync());
    }

    [Fact]
    public async Task Create_RejectsInvalidLinesWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("PoBadLines");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var none = await http.PostAsJsonAsync(OrdersRoot, Header(supplier, Array.Empty<object>()));
        using var notAList = await http.PostAsJsonAsync(OrdersRoot, Header(supplier, new { description = "X" }));
        using var noQuantity = await http.PostAsJsonAsync(OrdersRoot, Header(supplier, new[] { new { description = "X" } }));
        using var zero = await http.PostAsJsonAsync(OrdersRoot, Header(supplier, new[] { new { quantity_ordered = 0 } }));
        using var scale = await http.PostAsJsonAsync(OrdersRoot, Header(supplier, new[] { new { quantity_ordered = 1.00001m, unit_price = -1, tax_rate = 101, unit_weight = -2 } }));
        using var cascade = await http.PostAsJsonAsync(OrdersRoot, Header(supplier, new[] { new { quantity_ordered = 1, unit_price = 1, discount_cascade = new[] { 101, -1, 1, 1, 1, 1, 1 }, uom_conversion_factor = 0 } }));
        using var text = await http.PostAsJsonAsync(OrdersRoot, Header(supplier, new[] { new { quantity_ordered = 1, unit_price = 1, description = new string('d', 256), uom = new string('u', 21), base_uom = new string('b', 21) } }));
        using var types = await http.PostAsJsonAsync(OrdersRoot, Header(supplier, new[] { new { quantity_ordered = "many", unit_price = "free", expected_delivery_date = "soon" } }));

        Assert.Equal(["lines"], await none.ErrorKeysAsync());
        Assert.Equal(["lines"], await notAList.ErrorKeysAsync());
        Assert.Equal(["lines.0.quantity_ordered"], await noQuantity.ErrorKeysAsync());
        Assert.Equal(["lines.0.quantity_ordered"], await zero.ErrorKeysAsync());
        Assert.Equal(["lines.0.quantity_ordered", "lines.0.tax_rate", "lines.0.unit_price", "lines.0.unit_weight"], await scale.ErrorKeysAsync());
        Assert.Equal(["lines.0.discount_cascade", "lines.0.discount_cascade.0", "lines.0.discount_cascade.1", "lines.0.uom_conversion_factor"], await cascade.ErrorKeysAsync());
        Assert.Equal(["lines.0.base_uom", "lines.0.description", "lines.0.uom"], await text.ErrorKeysAsync());
        Assert.Equal(["lines.0.expected_delivery_date", "lines.0.quantity_ordered", "lines.0.unit_price"], await types.ErrorKeysAsync());
    }

    [Fact]
    public async Task Create_ReportsTheTypeErrorsOfTheHeader()
    {
        var world = await factory.SeedProcurementWorldAsync("PoTypes");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrdersRoot, new { supplier_id = "x", order_date = "31/12/2026", expected_delivery_date = 5, currency = 3, exchange_rate = "fast", shipping_address = "Main street", lines = "none" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["currency", "exchange_rate", "expected_delivery_date", "lines", "order_date", "shipping_address", "supplier_id"], await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_CreatesTheOrderOnlyOnce()
    {
        var world = await factory.SeedProcurementWorldAsync("PoIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "po-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(OrdersRoot, ValidOrderBody(supplier), key);
        using var replay = await http.PostIdempotentAsync(OrdersRoot, ValidOrderBody(supplier), key);
        var list = await http.ReadDataAsync(OrdersRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task Show_ReturnsTheOrderWithItsSupplierLinesAndEmptyRelations()
    {
        var world = await factory.SeedProcurementWorldAsync("PoShow");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1", "Acme Bolts");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.ReadDataAsync($"{OrdersRoot}/{order}");

        Assert.Equal((order.ToString(), supplier.ToString(), "approved", "110.00"), (data.Id(), data.GetProperty("supplier_id").GetString(), data.GetProperty("status").GetString(), data.GetProperty("total_amount").GetString()));
        Assert.Equal(("SUP-1", "Acme Bolts"), (data.GetProperty("supplier").GetProperty("supplier_code").GetString(), data.GetProperty("supplier").GetProperty("company_name").GetString()));
        Assert.Equal("Seed line", Assert.Single(data.GetProperty("lines").EnumerateArray()).GetProperty("description").GetString());
        Assert.Equal((0, 0, 0), (data.GetProperty("source_requisition_links").GetArrayLength(), data.GetProperty("receipts").GetArrayLength(), data.GetProperty("shipping_address").GetArrayLength()));
    }

    [Fact]
    public async Task Show_ReturnsTheOrderOr404()
    {
        var world = await factory.SeedProcurementWorldAsync("PoShow404");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await http.GetAtAsync($"{OrdersRoot}/{Guid.NewGuid()}");
        using var malformed = await http.GetAtAsync($"{OrdersRoot}/not-a-guid");

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, malformed.StatusCode);
    }

    [Fact]
    public async Task List_ReturnsTheOrdersNewestFirstWithTheirSupplierAndLines()
    {
        var world = await factory.SeedProcurementWorldAsync("PoList");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var first = await factory.AddProcurementOrderAsync(world.Tenant, supplier);
        var second = await factory.AddProcurementOrderAsync(world.Tenant, supplier);
        var third = await factory.AddProcurementOrderAsync(world.Tenant, supplier);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var all = await http.ReadDataAsync(OrdersRoot);

        Assert.Equal([third.ToString(), second.ToString(), first.ToString()], all.EnumerateArray().Select(o => o.Id()));
        var row = all[0];
        Assert.Equal(supplier.ToString(), row.GetProperty("supplier").GetProperty("id").GetString());
        Assert.Equal(1, row.GetProperty("lines").GetArrayLength());
    }

    [Fact]
    public async Task List_FiltersByStatusSupplierAndSearch()
    {
        var world = await factory.SeedProcurementWorldAsync("PoFilters");
        var one = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var two = await factory.AddSupplierAsync(world.Tenant, "SUP-2");
        var draft = await factory.AddProcurementOrderAsync(world.Tenant, one, configure: o => o.SetNotes("Urgent bolts"));
        var approved = await factory.AddProcurementOrderAsync(world.Tenant, one, PurchaseOrderStatus.Approved);
        var other = await factory.AddProcurementOrderAsync(world.Tenant, two);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var all = await http.ReadDataAsync(OrdersRoot);
        var byStatus = await http.ReadDataAsync($"{OrdersRoot}?status=approved");
        var bySupplier = await http.ReadDataAsync($"{OrdersRoot}?supplier_id={two}");
        var both = await http.ReadDataAsync($"{OrdersRoot}?supplier_id={one}&status=draft");
        var search = await http.ReadDataAsync($"{OrdersRoot}?search=URGENT");
        var number = await http.ReadDataAsync($"{OrdersRoot}?search=" + (await http.ReadDataAsync($"{OrdersRoot}/{other}")).GetProperty("po_number").GetString());
        var unknownStatus = await http.ReadDataAsync($"{OrdersRoot}?status=bogus");
        var badSupplier = await http.ReadDataAsync($"{OrdersRoot}?supplier_id=not-a-guid");
        var gridFilter = await http.ReadDataAsync($"{OrdersRoot}?filter[status][]=draft");

        Assert.Equal(3, all.GetArrayLength());
        Assert.Equal([approved.ToString()], byStatus.EnumerateArray().Select(o => o.Id()));
        Assert.Equal([other.ToString()], bySupplier.EnumerateArray().Select(o => o.Id()));
        Assert.Equal([draft.ToString()], both.EnumerateArray().Select(o => o.Id()));
        Assert.Equal([draft.ToString()], search.EnumerateArray().Select(o => o.Id()));
        Assert.Equal([other.ToString()], number.EnumerateArray().Select(o => o.Id()));
        Assert.Equal((0, 0), (unknownStatus.GetArrayLength(), badSupplier.GetArrayLength()));
        Assert.Equal(2, gridFilter.GetArrayLength());
    }

    [Fact]
    public async Task List_SortsWithTheLegacySortParameter()
    {
        var world = await factory.SeedProcurementWorldAsync("PoSort");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        _ = await factory.AddProcurementOrderAsync(world.Tenant, supplier, configure: o => o.SetTotals(30m, 0m, 30m));
        _ = await factory.AddProcurementOrderAsync(world.Tenant, supplier, configure: o => o.SetTotals(10m, 0m, 10m));
        _ = await factory.AddProcurementOrderAsync(world.Tenant, supplier, configure: o => o.SetTotals(20m, 0m, 20m));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var ascending = await http.ReadDataAsync($"{OrdersRoot}?sort=total_amount");
        var descending = await http.ReadDataAsync($"{OrdersRoot}?sort=-total_amount");
        var unknown = await http.ReadDataAsync($"{OrdersRoot}?sort=nonsense");
        var byNumber = await http.ReadDataAsync($"{OrdersRoot}?sort=po_number");

        Assert.Equal(["10.00", "20.00", "30.00"], ascending.EnumerateArray().Select(o => o.GetProperty("total_amount").GetString()));
        Assert.Equal(["30.00", "20.00", "10.00"], descending.EnumerateArray().Select(o => o.GetProperty("total_amount").GetString()));
        Assert.Equal(3, unknown.GetArrayLength());
        Assert.Equal(3, byNumber.GetArrayLength());
    }

    [Fact]
    public async Task List_PagesAndReturnsTheDistinctValuesOfAColumn()
    {
        var world = await factory.SeedProcurementWorldAsync("PoGrid");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        _ = await factory.AddProcurementOrderAsync(world.Tenant, supplier, configure: o => o.SetTotals(10m, 0m, 10m));
        _ = await factory.AddProcurementOrderAsync(world.Tenant, supplier, configure: o => o.SetTotals(20m, 0m, 20m));
        _ = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved, configure: o => o.SetTotals(30m, 0m, 30m));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var page = await http.GetAtAsync($"{OrdersRoot}?sort=total_amount&per_page=2&page=2");
        using var values = await http.GetAtAsync($"{OrdersRoot}?grid_values=status");

        var pageBody = await page.ReadJsonAsync();
        var meta = pageBody.GetProperty("meta");
        Assert.Equal(["30.00"], pageBody.GetProperty("data").EnumerateArray().Select(o => o.GetProperty("total_amount").GetString()));
        Assert.Equal((2, 2, 3, 2), (meta.GetProperty("current_page").GetInt32(), meta.GetProperty("per_page").GetInt32(), meta.GetProperty("total").GetInt32(), meta.GetProperty("last_page").GetInt32()));
        var valuesBody = await values.ReadJsonAsync();
        Assert.Equal("status", valuesBody.GetProperty("meta").GetProperty("column").GetString());
        var counts = valuesBody.GetProperty("data").EnumerateArray().ToDictionary(v => v.GetProperty("value").GetString()!, v => v.GetProperty("count").GetInt32(), StringComparer.Ordinal);
        Assert.Equal((2, 1), (counts["draft"], counts["approved"]));
    }

    [Fact]
    public async Task Update_ChangesTheFieldsThroughPutAndPatch()
    {
        var world = await factory.SeedProcurementWorldAsync("PoUpdate");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateProcurementOrderAsync(ValidOrderBody(supplier));

        using var put = await http.PutAsJsonAsync($"{OrdersRoot}/{id}", new { notes = "Rush", payment_terms_code = "NET30", incoterms = "EXW", expected_delivery_date = DateText(20), order_date = DateText(1) });
        using var patch = await http.PatchAsJsonAsync($"{OrdersRoot}/{id}", new { currency = "chf", exchange_rate = 1.25m, exchange_rate_source = "manual", shipping_address = new { city = "Basel" } });
        using var clear = await http.PatchAsJsonAsync($"{OrdersRoot}/{id}", new { notes = (string?)null });

        var updated = (await put.ReadJsonAsync()).GetProperty("data");
        var patched = (await patch.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal(("Rush", "NET30", "EXW", DateText(20), DateText(1)), (updated.GetProperty("notes").GetString(), updated.GetProperty("payment_terms_code").GetString(), updated.GetProperty("incoterms").GetString(), updated.GetProperty("expected_delivery_date").GetString(), updated.GetProperty("order_date").GetString()));
        Assert.Equal(("CHF", "1.250000", "manual", "Basel"), (patched.GetProperty("currency").GetString(), patched.GetProperty("exchange_rate").GetString(), patched.GetProperty("exchange_rate_source").GetString(), patched.GetProperty("shipping_address").GetProperty("city").GetString()));
        Assert.Equal(JsonValueKind.Null, (await clear.ReadJsonAsync()).GetProperty("data").GetProperty("notes").ValueKind);
    }

    [Fact]
    public async Task Update_ReplacesTheLinesAndRecomputesTheTotals()
    {
        var world = await factory.SeedProcurementWorldAsync("PoReplace");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateProcurementOrderAsync(ValidOrderBody(supplier));
        var lines = new[]
        {
            new { description = "Plates", quantity_ordered = 2m, unit_price = 50m, tax_rate = 10m },
            new { description = "Nuts", quantity_ordered = 1m, unit_price = 25.5m, tax_rate = 10m },
        };

        using var response = await http.PutAsJsonAsync($"{OrdersRoot}/{id}", new { lines });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var stored = await factory.OrderLinesAsync(id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("125.50", "12.55", "138.05"), (data.GetProperty("net_amount").GetString(), data.GetProperty("tax_amount").GetString(), data.GetProperty("total_amount").GetString()));
        Assert.Equal(["Plates", "Nuts"], data.GetProperty("lines").EnumerateArray().Select(l => l.GetProperty("description").GetString()));
        Assert.Equal([(1, "Plates", 2m, 100m), (2, "Nuts", 1m, 25.5m)], stored);
        Assert.Equal(1, await factory.DeletedLineCountAsync(id));
    }

    [Fact]
    public async Task Update_WithoutLines_KeepsTheCurrentOnes()
    {
        var world = await factory.SeedProcurementWorldAsync("PoKeep");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateProcurementOrderAsync(ValidOrderBody(supplier));

        using var response = await http.PutAsJsonAsync($"{OrdersRoot}/{id}", new { notes = "Only notes" });
        var stored = await factory.OrderLinesAsync(id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal((1, "Bolts", 10m, 100m), Assert.Single(stored));
        Assert.Equal(110m, (await factory.OrderStateAsync(id)).Total);
    }

    [Fact]
    public async Task Update_RejectsInvalidPayloadsWith422AndUnknownOrdersWith404()
    {
        var world = await factory.SeedProcurementWorldAsync("PoUpdateBad");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateProcurementOrderAsync(ValidOrderBody(supplier));
        var path = $"{OrdersRoot}/{id}";

        using var prohibited = await http.PutAsJsonAsync(path, new { supplier_id = supplier, supplier_contract_id = Guid.NewGuid(), po_number = "PO-X" });
        using var noLines = await http.PutAsJsonAsync(path, new { lines = Array.Empty<object>() });
        using var notAList = await http.PutAsJsonAsync(path, new { lines = "none" });
        using var nullDate = await http.PutAsJsonAsync(path, new { expected_delivery_date = (string?)null });
        using var currency = await http.PutAsJsonAsync(path, new { currency = "EU", exchange_rate = 0 });
        using var badLine = await http.PutAsJsonAsync(path, new { lines = new[] { new { description = "X" } } });
        using var missing = await http.PutAsJsonAsync($"{OrdersRoot}/{Guid.NewGuid()}", new { notes = "X" });

        Assert.Equal(["po_number", "supplier_contract_id", "supplier_id"], await prohibited.ErrorKeysAsync());
        Assert.Equal(["lines"], await noLines.ErrorKeysAsync());
        Assert.Equal(["lines"], await notAList.ErrorKeysAsync());
        Assert.Equal(["expected_delivery_date"], await nullDate.ErrorKeysAsync());
        Assert.Equal(["currency", "exchange_rate"], await currency.ErrorKeysAsync());
        Assert.Equal(["lines.0.quantity_ordered"], await badLine.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(110m, (await factory.OrderStateAsync(id)).Total);
    }

    [Theory]
    [InlineData("pending_approval")]
    [InlineData("approved")]
    [InlineData("sent")]
    [InlineData("rejected")]
    [InlineData("cancelled")]
    public async Task Update_AndDelete_AreForbiddenWhenTheOrderIsNotADraft(string status)
    {
        var world = await factory.SeedProcurementWorldAsync("PoNotDraft");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, status);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var put = await http.PutAsJsonAsync($"{OrdersRoot}/{order}", new { notes = "X" });
        using var patch = await http.PatchAsJsonAsync($"{OrdersRoot}/{order}", new { notes = "X" });
        using var delete = await http.DeleteAsync($"{OrdersRoot}/{order}");

        Assert.Equal(HttpStatusCode.Forbidden, put.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, patch.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
        Assert.True(await factory.OrderExistsAsync(order));
        Assert.Equal(status, (await factory.OrderStateAsync(order)).Status);
    }

    [Fact]
    public async Task Update_AndDelete_AreForbiddenForALockedDraft()
    {
        var world = await factory.SeedProcurementWorldAsync("PoLocked");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier);
        await factory.ForceAsync<PurchaseOrder>(order, nameof(PurchaseOrder.IsLocked), value: true);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var update = await http.PutAsJsonAsync($"{OrdersRoot}/{order}", new { notes = "X" });
        using var delete = await http.DeleteAsync($"{OrdersRoot}/{order}");

        Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
        Assert.True(await factory.OrderExistsAsync(order));
    }

    [Fact]
    public async Task Delete_RemovesTheDraftAndReturnsTheEnvelope()
    {
        var world = await factory.SeedProcurementWorldAsync("PoDelete");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateProcurementOrderAsync(ValidOrderBody(supplier));

        using var delete = await http.DeleteAsync($"{OrdersRoot}/{id}");
        using var show = await http.GetAtAsync($"{OrdersRoot}/{id}");
        using var again = await http.DeleteAsync($"{OrdersRoot}/{id}");
        var list = await http.ReadDataAsync(OrdersRoot);

        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await delete.ReadJsonAsync()).GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(0, list.GetArrayLength());
        Assert.False(await factory.OrderExistsAsync(id));
    }

    private static object Header(Guid supplier, object lines) => new
    {
        supplier_id = supplier,
        order_date = DateText(0),
        expected_delivery_date = DateText(1),
        lines,
    };
}
