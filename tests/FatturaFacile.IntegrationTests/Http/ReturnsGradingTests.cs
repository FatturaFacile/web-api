// <copyright file="ReturnsGradingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.ReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The grading inspections and the refurbished items: restock of a grade A unit, B-stock conversion with the devalued cost, return to
/// the supplier, scrap, the work order of a refurbished item, validation, access and company isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ReturnsGradingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Inspections = Root + "/grading-inspections";

    private const string Items = Root + "/refurbished-items";

    private static readonly string[] Photos = ["https://photos.example/1.jpg", "https://photos.example/2.jpg"];

    [Fact]
    public async Task GradeA_RestocksTheUnitAndUpdatesTheCustomerReturn()
    {
        var world = await factory.SeedReturnsWorldAsync("GradeA");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);
        _ = await factory.AddStockedProductAsync(world, warehouse);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 5);
        var customerReturn = await client.RequestReturnAsync(world, sale);
        var returnId = customerReturn.Id();
        var lineId = customerReturn.GetProperty("lines")[0].Id();

        var graded = await client.GradeAsync(new
        {
            customer_return_id = returnId,
            customer_return_line_id = lineId,
            product_id = world.Product,
            serial_number = "SN-1",
            lot_number = "LOT-1",
            quantity_inspected = 2,
            grade = "grade_a",
            disposition = "restock_primary",
            checklist = new { screen = true, box = "ok" },
            photo_urls = Photos,
            original_unit_cost = 40,
            devaluation_percent = 50,
            inspector_notes = "As new",
        });
        using var shown = await client.GetAtAsync($"{Root}/customer-returns/{returnId}");
        var after = (await shown.ReadJsonAsync()).GetProperty("data");

        Assert.Equal((Number(1), "grade_a", "restock_primary", 2m, 40m, 0m, 40m, warehouse.ToString(), "Returned router", "SN-1", "LOT-1", "As new"), (graded.GetProperty("inspection_number").GetString(), graded.GetProperty("grade").GetString(), graded.GetProperty("disposition").GetString(), graded.GetProperty("quantity_inspected").AsDecimal(), graded.GetProperty("original_unit_cost").AsDecimal(), graded.GetProperty("devaluation_percent").AsDecimal(), graded.GetProperty("revalued_unit_cost").AsDecimal(), graded.GetProperty("target_warehouse_id").GetString(), graded.GetProperty("product_name").GetString(), graded.GetProperty("serial_number").GetString(), graded.GetProperty("lot_number").GetString(), graded.GetProperty("inspector_notes").GetString()));
        Assert.Equal((returnId, lineId), (graded.GetProperty("customer_return_id").GetString(), graded.GetProperty("customer_return_line_id").GetString()));
        Assert.Equal((2, Photos[0]), (graded.GetProperty("photo_urls").GetArrayLength(), graded.GetProperty("photo_urls")[0].GetString()));
        Assert.True(graded.GetProperty("checklist").GetProperty("screen").GetBoolean());
        Assert.NotEqual(JsonValueKind.Null, graded.GetProperty("stock_movement_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, graded.GetProperty("refurbished_item_id").ValueKind);
        Assert.Equal(2m, await OnHandOfAsync(world.Product));
        Assert.Equal(("inspected", "grade_a", "restock_primary", 2m), (after.GetProperty("status").GetString(), after.GetProperty("lines")[0].GetProperty("grade").GetString(), after.GetProperty("lines")[0].GetProperty("disposition").GetString(), after.GetProperty("lines")[0].GetProperty("quantity_inspected").AsDecimal()));
        Assert.NotEqual(JsonValueKind.Null, after.GetProperty("inspected_at").ValueKind);
    }

    [Fact]
    public async Task GradeB_ConvertsTheUnitIntoADevaluedBStockItemAndTheWorkOrderCompletes()
    {
        var world = await factory.SeedReturnsWorldAsync("GradeB");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);
        _ = await factory.AddStockedProductAsync(world, warehouse);
        var outlet = await factory.AddWarehouseAsync(world.Tenant, "Outlet");
        _ = await factory.AddBinAsync(world.Tenant, outlet, "storage", "storage");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var graded = await client.GradeAsync(new { product_id = world.Product, quantity_inspected = 2, grade = "grade_b", disposition = "convert_b_stock", photo_urls = Photos, original_unit_cost = 100, refurbishment_cost = 5, suggested_sale_price = 120, serial_number = "SN-B" });
        var again = await client.GradeAsync(new { product_id = world.Product, quantity_inspected = 1, grade = "grade_b", disposition = "convert_b_stock", photo_urls = Photos, original_unit_cost = 90, devaluation_percent = 10, work_order_status = "in_progress", work_order_steps = new { cleaning = true } });
        using var items = await client.GetAtAsync(Items);
        var rows = (await items.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var item = rows.Single(r => string.Equals(r.Id(), graded.GetProperty("refurbished_item_id").GetString(), StringComparison.Ordinal));
        var second = rows.Single(r => string.Equals(r.Id(), again.GetProperty("refurbished_item_id").GetString(), StringComparison.Ordinal));
        var bStockProduct = Guid.Parse(item.GetProperty("refurbished_product_id").GetString()!);
        var products = await BStockProductsAsync(world.Product);

        Assert.Equal((outlet.ToString(), "grade_b", 20m, 80m), (graded.GetProperty("target_warehouse_id").GetString(), graded.GetProperty("grade").GetString(), graded.GetProperty("devaluation_percent").AsDecimal(), graded.GetProperty("revalued_unit_cost").AsDecimal()));
        Assert.StartsWith("RET-", graded.GetProperty("refurbished_sku").GetString(), StringComparison.Ordinal);
        Assert.Contains("-BSTOCK-B-", graded.GetProperty("refurbished_sku").GetString(), StringComparison.Ordinal);
        Assert.NotEqual(JsonValueKind.Null, graded.GetProperty("stock_movement_id").ValueKind);
        Assert.Equal((2, 10m, 81m), (rows.Count, again.GetProperty("devaluation_percent").AsDecimal(), again.GetProperty("revalued_unit_cost").AsDecimal()));
        Assert.Equal((graded.GetProperty("refurbished_item_id").GetString(), "grade_b", 100m, 20m, 5m, 85m, 120m, "completed", true, outlet.ToString(), "Returned router", "SN-B"), (item.Id(), item.GetProperty("grade").GetString(), item.GetProperty("original_cost").AsDecimal(), item.GetProperty("devaluation_percent").AsDecimal(), item.GetProperty("refurbishment_cost").AsDecimal(), item.GetProperty("new_unit_cost").AsDecimal(), item.GetProperty("suggested_sale_price").AsDecimal(), item.GetProperty("work_order_status").GetString(), item.GetProperty("is_available").GetBoolean(), item.GetProperty("warehouse_id").GetString(), item.GetProperty("original_product_name").GetString(), item.GetProperty("serial_number").GetString()));
        Assert.True(item.GetProperty("work_order_steps").GetProperty("cleaning").GetBoolean());
        Assert.True(item.GetProperty("work_order_steps").GetProperty("relabeling").GetBoolean());
        Assert.Equal(("in_progress", 81m), (second.GetProperty("work_order_status").GetString(), second.GetProperty("new_unit_cost").AsDecimal()));
        Assert.Single(products);
        Assert.Equal((3m, 81m), (await OnHandOfAsync(bStockProduct), products[0].CostPrice));

        var completed = await Post($"{Items}/{item.Id()}/complete-work-order", new { refurbishment_cost = 10, suggested_sale_price = 150, is_available = false, notes = "Polished", work_order_steps = new { polish = true } });
        var untouched = await Post($"{Items}/{item.Id()}/complete-work-order", new { });
        var pending = await Post($"{Items}/{item.Id()}/complete-work-order", new { work_order_status = "pending_reconditioning", is_available = false });
        using var invalid = await client.PostAsJsonAsync($"{Items}/{item.Id()}/complete-work-order", new { work_order_status = "done", refurbishment_cost = -1, suggested_sale_price = -1, notes = new string('n', 2001), is_available = "x" });
        using var missing = await client.PostAsJsonAsync($"{Items}/{Guid.NewGuid()}/complete-work-order", new { });

        Assert.Equal(("completed", 90m, 150m, false, "Polished"), (completed.GetProperty("work_order_status").GetString(), completed.GetProperty("new_unit_cost").AsDecimal(), completed.GetProperty("suggested_sale_price").AsDecimal(), completed.GetProperty("is_available").GetBoolean(), completed.GetProperty("notes").GetString()));
        Assert.True(completed.GetProperty("work_order_steps").GetProperty("polish").GetBoolean());
        Assert.Equal(("completed", 90m, 150m, true, "Polished"), (untouched.GetProperty("work_order_status").GetString(), untouched.GetProperty("new_unit_cost").AsDecimal(), untouched.GetProperty("suggested_sale_price").AsDecimal(), untouched.GetProperty("is_available").GetBoolean(), untouched.GetProperty("notes").GetString()));
        Assert.True(untouched.GetProperty("work_order_steps").GetProperty("polish").GetBoolean());
        Assert.Equal(("pending_reconditioning", false), (pending.GetProperty("work_order_status").GetString(), pending.GetProperty("is_available").GetBoolean()));
        Assert.Equal(["is_available", "notes", "refurbishment_cost", "suggested_sale_price", "work_order_status"], await invalid.ErrorKeysAsync());
        Assert.Equal((HttpStatusCode.NotFound, "refurbished_item_not_found"), (missing.StatusCode, await missing.ProblemCodeAsync()));

        async Task<JsonElement> Post(string path, object body)
        {
            using var response = await client.PostAsJsonAsync(path, body);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return (await response.ReadJsonAsync()).GetProperty("data").Clone();
        }
    }

    [Fact]
    public async Task GradeC_FallsBackToThePrimaryWarehouseAndUsesTheDefaultDevaluation()
    {
        var world = await factory.SeedReturnsWorldAsync("GradeC");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);
        _ = await factory.AddStockedProductAsync(world, warehouse);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var graded = await client.GradeAsync(new { product_id = world.Product, quantity_inspected = 1, grade = "grade_c", disposition = "scrap", photo_urls = Photos, original_unit_cost = 200 });
        using var items = await client.GetAtAsync(Items + "?grade=grade_c");
        using var none = await client.GetAtAsync(Items + "?grade=grade_a");
        var item = (await items.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single();

        Assert.Equal((warehouse.ToString(), 35m, 130m), (graded.GetProperty("target_warehouse_id").GetString(), graded.GetProperty("devaluation_percent").AsDecimal(), graded.GetProperty("revalued_unit_cost").AsDecimal()));
        Assert.Contains("-BSTOCK-C-", item.GetProperty("refurbished_sku").GetString(), StringComparison.Ordinal);
        Assert.Equal(0, (await none.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1m, await OnHandOfAsync(Guid.Parse(item.GetProperty("refurbished_product_id").GetString()!)));
    }

    [Fact]
    public async Task ReturnToSupplier_ReceivesTheUnitAndDraftsASupplierReturn()
    {
        var world = await factory.SeedReturnsWorldAsync("GradeRtv");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);
        _ = await factory.AddStockedProductAsync(world, warehouse);
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6], "Router maker");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var noSupplier = await client.PostAsJsonAsync(Inspections, new { product_id = world.Product, quantity_inspected = 1, grade = "scrap_or_supplier", disposition = "return_to_supplier", photo_urls = Photos });
        using var unknownSupplier = await client.PostAsJsonAsync(Inspections, new { product_id = world.Product, quantity_inspected = 1, grade = "scrap_or_supplier", disposition = "return_to_supplier", photo_urls = Photos, supplier_id = Guid.NewGuid() });
        var graded = await client.GradeAsync(new { product_id = world.Product, quantity_inspected = 3, grade = "scrap_or_supplier", disposition = "return_to_supplier", photo_urls = Photos, supplier_id = supplier, original_unit_cost = 25, serial_number = "SN-R", lot_number = "LOT-R" });
        using var returns = await client.GetAtAsync($"{Root}/supplier-returns/{graded.GetProperty("supplier_return_id").GetString()}");
        var supplierReturn = (await returns.ReadJsonAsync()).GetProperty("data");
        var line = supplierReturn.GetProperty("lines")[0];

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "supplier_id", "supplier_return_supplier_unknown"), (noSupplier.StatusCode, await noSupplier.ErrorKeyListAsync(), await noSupplier.ProblemCodeAsync()));
        Assert.Equal(["supplier_id"], await unknownSupplier.ErrorKeysAsync());
        Assert.Equal((supplier.ToString(), warehouse.ToString()), (graded.GetProperty("supplier_id").GetString(), graded.GetProperty("target_warehouse_id").GetString()));
        Assert.Equal(3m, await OnHandOfAsync(world.Product));
        Assert.Equal(("draft", "defective", graded.GetProperty("inspection_number").GetString(), "Router maker", 75m), (supplierReturn.GetProperty("status").GetString(), supplierReturn.GetProperty("reason_code").GetString(), supplierReturn.GetProperty("notes").GetString(), supplierReturn.GetProperty("supplier_name").GetString(), supplierReturn.GetProperty("credit_expected").AsDecimal()));
        Assert.Equal((world.Product.ToString(), 3m, 25m, "SN-R", "LOT-R"), (line.GetProperty("product_id").GetString(), line.GetProperty("quantity").AsDecimal(), line.GetProperty("unit_cost").AsDecimal(), line.GetProperty("serial_number").GetString(), line.GetProperty("lot_number").GetString()));
    }

    [Fact]
    public async Task ScrappedUnit_MovesNoStock()
    {
        var world = await factory.SeedReturnsWorldAsync("GradeScrap");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);
        _ = await factory.AddStockedProductAsync(world, warehouse);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var graded = await client.GradeAsync(new { product_id = world.Product, quantity_inspected = 1, grade = "scrap_or_supplier", disposition = "scrap", photo_urls = Photos });

        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null), (graded.GetProperty("stock_movement_id").ValueKind, graded.GetProperty("target_warehouse_id").ValueKind, graded.GetProperty("refurbished_item_id").ValueKind, graded.GetProperty("supplier_return_id").ValueKind));
        Assert.Equal(0m, await OnHandOfAsync(world.Product));
    }

    [Fact]
    public async Task GradingInspection_IsValidated()
    {
        var world = await factory.SeedReturnsWorldAsync("GradeValidate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var valid = new { product_id = world.Product, quantity_inspected = 1, grade = "grade_a", disposition = "restock_primary", photo_urls = Photos };

        using var empty = await client.PostAsJsonAsync(Inspections, new { });
        using var noPhotos = await client.PostAsJsonAsync(Inspections, new { product_id = world.Product, quantity_inspected = 1, grade = "grade_a", disposition = "scrap", photo_urls = Array.Empty<string>() });
        using var blankPhoto = await client.PostAsJsonAsync(Inspections, new { product_id = world.Product, quantity_inspected = 1, grade = "grade_a", disposition = "scrap", photo_urls = new[] { " " } });
        using var badValues = await client.PostAsJsonAsync(Inspections, new { product_id = world.Product, quantity_inspected = 0, grade = "grade_z", disposition = "burn", photo_urls = Photos, devaluation_percent = 101, original_unit_cost = -1, work_order_status = "done", inspector_notes = new string('n', 2001) });
        using var badTypes = await client.PostAsJsonAsync(Inspections, new { product_id = "x", quantity_inspected = "abc", grade = "grade_a", disposition = "scrap", photo_urls = "https://photos.example/1.jpg", checklist = "text", work_order_steps = 5 });
        using var foreignProduct = await client.PostAsJsonAsync(Inspections, new { product_id = world.ForeignProduct, quantity_inspected = 1, grade = "grade_a", disposition = "scrap", photo_urls = Photos });
        using var noWarehouse = await client.PostAsJsonAsync(Inspections, valid);
        using var badWarehouse = await client.PostAsJsonAsync(Inspections, new { product_id = world.Product, quantity_inspected = 1, grade = "grade_a", disposition = "restock_primary", photo_urls = Photos, target_warehouse_id = Guid.NewGuid() });
        using var badFilter = await client.GetAtAsync(Inspections + "?grade=nothing");

        Assert.Equal(["disposition", "grade", "photo_urls", "product_id", "quantity_inspected"], await empty.ErrorKeysAsync());
        Assert.Equal(["photo_urls"], await noPhotos.ErrorKeysAsync());
        Assert.Equal(["photo_urls.0"], await blankPhoto.ErrorKeysAsync());
        Assert.Equal(["devaluation_percent", "disposition", "grade", "inspector_notes", "original_unit_cost", "quantity_inspected", "work_order_status"], await badValues.ErrorKeysAsync());
        Assert.Equal(["checklist", "photo_urls", "product_id", "quantity_inspected", "work_order_steps"], await badTypes.ErrorKeysAsync());
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "product_id", "warranty_product_unknown"), (foreignProduct.StatusCode, await foreignProduct.ErrorKeyListAsync(), await foreignProduct.ProblemCodeAsync()));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "target_warehouse_id", "return_warehouse_required"), (noWarehouse.StatusCode, await noWarehouse.ErrorKeyListAsync(), await noWarehouse.ProblemCodeAsync()));
        Assert.Equal(["target_warehouse_id"], await badWarehouse.ErrorKeysAsync());
        Assert.Equal(0, (await badFilter.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task GradingInspections_AreListedByGrade()
    {
        var world = await factory.SeedReturnsWorldAsync("GradeList");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);
        _ = await factory.AddStockedProductAsync(world, warehouse);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.GradeAsync(new { product_id = world.Product, quantity_inspected = 1, grade = "grade_a", disposition = "restock_primary", photo_urls = Photos });
        var scrap = await client.GradeAsync(new { product_id = world.Product, quantity_inspected = 1, grade = "scrap_or_supplier", disposition = "scrap", photo_urls = Photos });

        async Task<JsonElement> ListAsync(string query)
        {
            using var response = await client.GetAtAsync(Inspections + query);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return (await response.ReadJsonAsync()).Clone();
        }

        var totals = new List<int>();
        foreach (var query in new[] { string.Empty, "?grade=grade_a", "?grade=scrap_or_supplier", "?grade=grade_c" })
        {
            totals.Add((await ListAsync(query)).GetProperty("meta").GetProperty("total").GetInt32());
        }

        Assert.Equal([2, 1, 1, 0], totals);
        var sorted = await ListAsync("?sort_by=inspection_number&sort_dir=asc");
        Assert.Equal([Number(1), Number(2)], [.. sorted.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("inspection_number").GetString()!)]);
        Assert.Equal(scrap.Id(), (await ListAsync(string.Empty)).GetProperty("data")[0].Id());
    }

    [Fact]
    public async Task Grading_ReadsAndWritesOnlyWithTheModuleAccess()
    {
        var world = await factory.SeedReturnsWorldAsync("GradeAccess");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);
        _ = await factory.AddStockedProductAsync(world, warehouse);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var body = new { product_id = world.Product, quantity_inspected = 1, grade = "scrap_or_supplier", disposition = "scrap", photo_urls = Photos };
        _ = await owner.GradeAsync(body);
        var convert = await owner.GradeAsync(new { product_id = world.Product, quantity_inspected = 1, grade = "grade_b", disposition = "convert_b_stock", photo_urls = Photos });

        async Task<HttpStatusCode[]> TryAsync(HttpClient client)
        {
            using var inspections = await client.GetAtAsync(Inspections);
            using var items = await client.GetAtAsync(Items);
            using var store = await client.PostAsJsonAsync(Inspections, body);
            using var complete = await client.PostAsJsonAsync($"{Items}/{convert.GetProperty("refurbished_item_id").GetString()}/complete-work-order", new { });
            return [inspections.StatusCode, items.StatusCode, store.StatusCode, complete.StatusCode];
        }

        const HttpStatusCode forbidden = HttpStatusCode.Forbidden;
        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.OK, forbidden, forbidden], await TryAsync(reader));
        Assert.Equal(Enumerable.Repeat(forbidden, 4), await TryAsync(denied));
    }

    [Fact]
    public async Task Grading_OfAnotherCompanyIsInvisible()
    {
        var world = await factory.SeedReturnsWorldAsync("GradeTenantA");
        var other = await factory.SeedReturnsWorldAsync("GradeTenantB");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);
        _ = await factory.AddStockedProductAsync(world, warehouse);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var convert = await client.GradeAsync(new { product_id = world.Product, quantity_inspected = 1, grade = "grade_b", disposition = "convert_b_stock", photo_urls = Photos });

        using var inspections = await foreign.GetAtAsync(Inspections);
        using var items = await foreign.GetAtAsync(Items);
        using var complete = await foreign.PostAsJsonAsync($"{Items}/{convert.GetProperty("refurbished_item_id").GetString()}/complete-work-order", new { });
        using var store = await foreign.PostAsJsonAsync(Inspections, new { product_id = world.Product, quantity_inspected = 1, grade = "grade_a", disposition = "scrap", photo_urls = Photos });

        Assert.Equal((0, 0, HttpStatusCode.NotFound, HttpStatusCode.UnprocessableEntity), ((await inspections.ReadJsonAsync()).GetProperty("data").GetArrayLength(), (await items.ReadJsonAsync()).GetProperty("data").GetArrayLength(), complete.StatusCode, store.StatusCode));
    }

    private static string Number(int sequence) => string.Create(CultureInfo.InvariantCulture, $"GRD-{Today.Year}-{sequence:0000}");

    private Task<decimal> OnHandOfAsync(Guid product) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var ids = await ctx.StockItems.IgnoreQueryFilters().Where(i => i.ProductId == product).Select(i => i.Id).ToListAsync();
            var quants = await ctx.StockQuants.IgnoreQueryFilters().Where(q => ids.Contains(q.StockItemId)).ToListAsync();
            return quants.Sum(q => q.QuantityOnHand);
        });

    private Task<List<CatalogProduct>> BStockProductsAsync(Guid original) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var sku = (await ctx.CatalogProducts.IgnoreQueryFilters().SingleAsync(p => p.Id == original)).Sku + "-BSTOCK-B";
            return await ctx.CatalogProducts.IgnoreQueryFilters().Where(p => p.Sku == sku).ToListAsync();
        });
}
