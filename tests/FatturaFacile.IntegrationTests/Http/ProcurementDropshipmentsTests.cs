// <copyright file="ProcurementDropshipmentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementDropshipmentsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementDropshipmentsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Create_PlacesTheSupplierOrderOfADropshipSalesOrder()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpCreate");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var (salesOrder, items) = await factory.AddDropshipSalesOrderAsync(world.Tenant, quantities: [5m, 2m]);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(DropshipmentsRoot, CreateBody(salesOrder, supplier, items), HttpStatusCode.Created);

        Assert.Equal("pending", data.GetProperty("status").GetString());
        Assert.Equal(salesOrder.ToString(), data.GetProperty("sales_order_id").GetString());
        Assert.Equal("Final Customer", data.GetProperty("recipient_name").GetString());
        Assert.Equal("CH", data.GetProperty("recipient_country_code").GetString());
        Assert.Equal("auto", data.GetProperty("vat_scheme_source").GetString());
        Assert.False(string.IsNullOrEmpty(data.GetProperty("vat_scheme").GetString()));
        var order = Guid.Parse(data.GetProperty("purchase_order_id").GetString()!);
        Assert.Equal(2, (await factory.LineIdsAsync(order)).Length);
        Assert.Equal(1, await factory.DropshipmentCountAsync(salesOrder));
    }

    [Fact]
    public async Task Create_ForTheSameSalesOrderAndSupplierReturnsTheExistingDropshipment()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpAgain");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var (salesOrder, items) = await factory.AddDropshipSalesOrderAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await http.PostForDataAsync(DropshipmentsRoot, CreateBody(salesOrder, supplier, items), HttpStatusCode.Created);
        using var second = await http.PostAsJsonAsync(DropshipmentsRoot, CreateBody(salesOrder, supplier, items));

        Assert.True(second.IsSuccessStatusCode);
        Assert.Equal(first.GetProperty("id").GetString(), (await second.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString());
        Assert.Equal(1, await factory.DropshipmentCountAsync(salesOrder));
    }

    [Fact]
    public async Task Create_ReplaysTheResponseOfARepeatedIdempotencyKey()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var (salesOrder, items) = await factory.AddDropshipSalesOrderAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = Guid.NewGuid().ToString();

        using var first = await http.PostIdempotentAsync(DropshipmentsRoot, CreateBody(salesOrder, supplier, items), key);
        using var replay = await http.PostIdempotentAsync(DropshipmentsRoot, CreateBody(salesOrder, supplier, items), key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(first.StatusCode, replay.StatusCode);
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(1, await factory.DropshipmentCountAsync(salesOrder));
    }

    [Fact]
    public async Task Create_RefusesAnInvalidBodyWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpInvalid");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var (salesOrder, items) = await factory.AddDropshipSalesOrderAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await http.PostAsJsonAsync(DropshipmentsRoot, new { });
        using var malformed = await http.PostRawBodyAsync(DropshipmentsRoot, "{ not json");
        using var typed = await http.PostAsJsonAsync(DropshipmentsRoot, new { sales_order_id = 5, supplier_id = "x", lines = "y" });
        using var badAddress = await http.PostAsJsonAsync(DropshipmentsRoot, new { sales_order_id = salesOrder, supplier_id = supplier, delivery_address = new { street = "S", postal_code = "1", city = "C", country_code = "SWITZERLAND", email = "nope" } });

        Assert.All(new[] { empty, malformed, typed, badAddress }, response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.Contains("sales_order_id", await empty.ErrorKeysAsync());
        Assert.Contains("delivery_address.street", await empty.ErrorKeysAsync());
        Assert.Equal(["lines", "sales_order_id", "supplier_id"], (await typed.ErrorKeysAsync()).Where(k => !k.StartsWith("delivery_address", StringComparison.Ordinal)));
        Assert.Equal(["delivery_address.country_code", "delivery_address.email"], await badAddress.ErrorKeysAsync());
        Assert.Equal(0, await factory.DropshipmentCountAsync(salesOrder));
        Assert.Single(items);
    }

    [Fact]
    public async Task Create_RefusesASalesOrderThatIsNotADropshipOrderOrNotKnown()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpNotDropship");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var (regular, items) = await factory.AddDropshipSalesOrderAsync(world.Tenant, dropship: false);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var notDropship = await http.PostAsJsonAsync(DropshipmentsRoot, CreateBody(regular, supplier, items));
        using var unknown = await http.PostAsJsonAsync(DropshipmentsRoot, CreateBody(Guid.NewGuid(), supplier, items));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notDropship.StatusCode);
        Assert.Equal(["sales_order_id"], await notDropship.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(["sales_order_id"], await unknown.ErrorKeysAsync());
        Assert.Equal(0, await factory.DropshipmentCountAsync(regular));
    }

    [Fact]
    public async Task Show_ReturnsTheDropshipmentWithItsVirtualStockMovements()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpShow");
        var (id, _, salesOrder) = await factory.AddDropshipmentAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.ReadDataAsync($"{DropshipmentsRoot}/{id}");

        Assert.Equal(id.ToString(), data.GetProperty("id").GetString());
        Assert.Equal(salesOrder.ToString(), data.GetProperty("sales_order_id").GetString());
        Assert.Equal("pending", data.GetProperty("status").GetString());
        Assert.Equal("Rome", data.GetProperty("recipient_city").GetString());
        Assert.Equal(0, data.GetProperty("virtual_stock_movements").GetArrayLength());
    }

    [Fact]
    public async Task Show_OfAnUnknownDropshipmentIsRejectedWith404()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpShowMissing");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{DropshipmentsRoot}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task IssueDdt_NumbersTheTransportDocumentOnce()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpDdt");
        var (id, _, _) = await factory.AddDropshipmentAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await http.PostForDataAsync($"{DropshipmentsRoot}/{id}/ddt", new { carrier = "DHL", tracking_number = "T-1", packages = 2, gross_weight = 12.5, shipment_date = "2026-12-03" }, HttpStatusCode.OK);
        var second = await http.PostForDataAsync($"{DropshipmentsRoot}/{id}/ddt", new { carrier = "UPS" }, HttpStatusCode.OK);

        var number = first.GetProperty("ddt_number").GetString();
        Assert.False(string.IsNullOrEmpty(number));
        Assert.Equal("ddt_issued", first.GetProperty("status").GetString());
        Assert.Equal(number, second.GetProperty("ddt_number").GetString());
        Assert.Equal(("ddt_issued", number), ((await factory.DropshipmentStateAsync(id)).Status, (await factory.DropshipmentStateAsync(id)).DdtNumber));
    }

    [Fact]
    public async Task IssueDdt_RefusesInvalidTransportDetailsWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpDdtInvalid");
        var (id, _, _) = await factory.AddDropshipmentAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var typed = await http.PostAsJsonAsync($"{DropshipmentsRoot}/{id}/ddt", new { carrier = 5, packages = "x" });
        using var malformed = await http.PostRawBodyAsync($"{DropshipmentsRoot}/{id}/ddt", "{ not json");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(["carrier", "packages"], await typed.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
        Assert.Null((await factory.DropshipmentStateAsync(id)).DdtNumber);
    }

    [Fact]
    public async Task IssueDdt_RefusesAnOrderThatCannotBeDispatchedWith403()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpDdtDraft");
        var (id, _, _) = await factory.AddDropshipmentAsync(world.Tenant, PurchaseOrderStatus.Draft);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{DropshipmentsRoot}/{id}/ddt", new { });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Null((await factory.DropshipmentStateAsync(id)).DdtNumber);
    }

    [Fact]
    public async Task RecordDelivery_OfAllOpenLinesDeliversTheDropshipment()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpDeliver");
        var (id, order, _) = await factory.AddDropshipmentAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync($"{DropshipmentsRoot}/{id}/deliveries", new { delivery_proof_reference = "POD-1", supplier_shipment_reference = "SHIP-1" }, HttpStatusCode.OK);

        Assert.Equal("delivered", data.GetProperty("status").GetString());
        Assert.Equal("POD-1", data.GetProperty("delivery_proof_reference").GetString());
        Assert.NotEqual(0, data.GetProperty("virtual_stock_movements").GetArrayLength());
        Assert.Equal("delivered", (await factory.DropshipmentStateAsync(id)).Status);
        Assert.NotEqual(0, await factory.MovementCountAsync(id));
        Assert.Single(await factory.LineIdsAsync(order));
    }

    [Fact]
    public async Task RecordDelivery_OfPartOfALineIsPartial()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpPartial");
        var (id, order, _) = await factory.AddDropshipmentAsync(world.Tenant);
        var line = (await factory.LineIdsAsync(order)).Single();
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync($"{DropshipmentsRoot}/{id}/deliveries", new { lines = new[] { new { purchase_order_line_id = line, quantity_delivered = 4m } } }, HttpStatusCode.OK);

        Assert.Equal("partially_delivered", data.GetProperty("status").GetString());
    }

    [Fact]
    public async Task RecordDelivery_RefusesInvalidBodiesAndForeignLinesWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpDeliverInvalid");
        var (id, _, _) = await factory.AddDropshipmentAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var typed = await http.PostAsJsonAsync($"{DropshipmentsRoot}/{id}/deliveries", new { delivered_at = "yesterday", lines = new[] { new { purchase_order_line_id = "x", quantity_delivered = "y" } } });
        using var foreign = await http.PostAsJsonAsync($"{DropshipmentsRoot}/{id}/deliveries", new { lines = new[] { new { purchase_order_line_id = Guid.NewGuid(), quantity_delivered = 1m } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(["delivered_at", "lines.0.purchase_order_line_id", "lines.0.quantity_delivered"], await typed.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        Assert.Equal(["lines"], await foreign.ErrorKeysAsync());
        Assert.Equal(0, await factory.MovementCountAsync(id));
    }

    [Fact]
    public async Task RecordDelivery_RefusesAnOrderThatCannotBeDispatchedWith403()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpDeliverDraft");
        var (id, _, _) = await factory.AddDropshipmentAsync(world.Tenant, PurchaseOrderStatus.Draft);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{DropshipmentsRoot}/{id}/deliveries", new { });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(0, await factory.MovementCountAsync(id));
    }

    [Fact]
    public async Task OverrideVatScheme_StoresTheDecisionOfAnAuthorisedRole()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpVat");
        var (id, _, _) = await factory.AddDropshipmentAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PutAsJsonAsync($"{DropshipmentsRoot}/{id}/vat-scheme", new { vat_scheme = "export", reason = "Agreed with the accountant" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("export", "manual", "Agreed with the accountant"), (data.GetProperty("vat_scheme").GetString(), data.GetProperty("vat_scheme_source").GetString(), data.GetProperty("vat_override_reason").GetString()));
        Assert.Equal(("export", "manual"), ((await factory.DropshipmentStateAsync(id)).VatScheme, (await factory.DropshipmentStateAsync(id)).VatSource));
    }

    [Fact]
    public async Task OverrideVatScheme_RefusesInvalidBodiesWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpVatInvalid");
        var (id, _, _) = await factory.AddDropshipmentAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await http.PutAsJsonAsync($"{DropshipmentsRoot}/{id}/vat-scheme", new { });
        using var unknown = await http.PutAsJsonAsync($"{DropshipmentsRoot}/{id}/vat-scheme", new { vat_scheme = "moon", reason = "Because" });
        using var shortReason = await http.PutAsJsonAsync($"{DropshipmentsRoot}/{id}/vat-scheme", new { vat_scheme = "export", reason = "no" });
        using var typed = await http.PutAsJsonAsync($"{DropshipmentsRoot}/{id}/vat-scheme", new { vat_scheme = 1, reason = new[] { 1 } });

        Assert.All(new[] { empty, unknown, shortReason, typed }, response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.Equal(["reason", "vat_scheme"], await empty.ErrorKeysAsync());
        Assert.Equal(["vat_scheme"], await unknown.ErrorKeysAsync());
        Assert.Equal(["reason"], await shortReason.ErrorKeysAsync());
        Assert.Equal(["reason", "vat_scheme"], await typed.ErrorKeysAsync());
        Assert.Equal("auto", (await factory.DropshipmentStateAsync(id)).VatSource);
    }

    [Fact]
    public async Task RecomputeVatScheme_RestoresTheAutomaticDecision()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpRecompute");
        var (id, _, _) = await factory.AddDropshipmentAsync(world.Tenant);
        var automatic = (await factory.DropshipmentStateAsync(id)).VatScheme;
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var changed = await http.PutAsJsonAsync($"{DropshipmentsRoot}/{id}/vat-scheme", new { vat_scheme = "import", reason = "Customs paperwork" });
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);

        var data = await http.PostForDataAsync($"{DropshipmentsRoot}/{id}/vat-scheme/recompute", new { }, HttpStatusCode.OK);

        Assert.Equal("auto", data.GetProperty("vat_scheme_source").GetString());
        Assert.Equal(automatic, data.GetProperty("vat_scheme").GetString());
        Assert.Equal("auto", (await factory.DropshipmentStateAsync(id)).VatSource);
    }

    [Fact]
    public async Task List_FiltersByStatusAndSalesOrderAndPaginates()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpList");
        var (first, _, firstSalesOrder) = await factory.AddDropshipmentAsync(world.Tenant);
        var (second, _, _) = await factory.AddDropshipmentAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.PostForDataAsync($"{DropshipmentsRoot}/{second}/ddt", new { }, HttpStatusCode.OK);

        var all = await http.ReadDataAsync(DropshipmentsRoot);
        var issued = await http.ReadDataAsync($"{DropshipmentsRoot}?status=ddt_issued");
        var pending = await http.ReadDataAsync($"{DropshipmentsRoot}?status=pending");
        var ofOrder = await http.ReadDataAsync($"{DropshipmentsRoot}?sales_order_id={firstSalesOrder}");
        var paged = await http.ReadDataAsync($"{DropshipmentsRoot}?per_page=1&page=2");

        Assert.Equal(2, all.GetArrayLength());
        Assert.Equal([second.ToString()], issued.EnumerateArray().Select(r => r.Id()));
        Assert.Equal([first.ToString()], pending.EnumerateArray().Select(r => r.Id()));
        Assert.Equal([first.ToString()], ofOrder.EnumerateArray().Select(r => r.Id()));
        Assert.Equal(1, paged.GetArrayLength());
    }
}
