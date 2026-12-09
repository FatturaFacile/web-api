// <copyright file="ProcurementPurchaseOrdersPricingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementAgreementsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementPurchaseOrdersPricingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Price_TheRequestedPriceWinsOverTheCataloguePriceList()
    {
        var world = await factory.SeedProcurementWorldAsync("PoPriceExplicit");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var catalog = await factory.AddCatalogAsync(world.Tenant, supplier);
        _ = await factory.AddPriceAsync(world.Tenant, catalog, 7m, validFromOffset: -10);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var line = await CreateAndReadLineAsync(http, supplier, new { description = "X", supplier_catalog_id = catalog, quantity_ordered = 2, unit_price = 3, tax_rate = 0 });

        Assert.Equal(("3.0000", "6.00", catalog.ToString()), (line.GetProperty("unit_price").GetString(), line.GetProperty("line_net_amount").GetString(), line.GetProperty("supplier_catalog_id").GetString()));
    }

    [Fact]
    public async Task Price_ComesFromTheValidCataloguePriceListEntry()
    {
        var world = await factory.SeedProcurementWorldAsync("PoPriceCatalog");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var catalog = await factory.AddCatalogAsync(world.Tenant, supplier, "PN-9", "Steel bolt", c => c.SetUom("BOX"));
        _ = await factory.AddPriceAsync(world.Tenant, catalog, 5m, validFromOffset: -10);
        _ = await factory.AddPriceAsync(world.Tenant, catalog, 4m, validFromOffset: -10, minQuantity: 10m);
        _ = await factory.AddPriceAsync(world.Tenant, catalog, 1m, validFromOffset: -20, validToOffset: -1);
        _ = await factory.AddPriceAsync(world.Tenant, catalog, 2m, validFromOffset: 5);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var small = await CreateAndReadLineAsync(http, supplier, new { supplier_catalog_id = catalog, quantity_ordered = 2, tax_rate = 0 });
        var large = await CreateAndReadLineAsync(http, supplier, new { supplier_catalog_id = catalog, quantity_ordered = 12, tax_rate = 0 });

        Assert.Equal(("5.0000", "10.00", "Steel bolt", "BOX"), (small.GetProperty("unit_price").GetString(), small.GetProperty("line_net_amount").GetString(), small.GetProperty("description").GetString(), small.GetProperty("uom").GetString()));
        Assert.Equal(("4.0000", "48.00"), (large.GetProperty("unit_price").GetString(), large.GetProperty("line_net_amount").GetString()));
    }

    [Fact]
    public async Task Price_WithoutAnyPriceSource_IsRejectedWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("PoPriceMissing");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var catalog = await factory.AddCatalogAsync(world.Tenant, supplier);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var noSource = await http.PostAsJsonAsync(OrdersRoot, Body(supplier, new { description = "X", quantity_ordered = 1 }));
        using var noList = await http.PostAsJsonAsync(OrdersRoot, Body(supplier, new { supplier_catalog_id = catalog, quantity_ordered = 1 }));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noSource.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noList.StatusCode);
        Assert.Equal(["lines.0.unit_price"], await noSource.ErrorKeysAsync());
        Assert.Equal(["lines.0.unit_price"], await noList.ErrorKeysAsync());
    }

    [Fact]
    public async Task Price_OfAnotherSuppliersCatalogueEntry_IsRejectedWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("PoCatalogOwner");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var other = await factory.AddSupplierAsync(world.Tenant, "SUP-2");
        var catalog = await factory.AddCatalogAsync(world.Tenant, other);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrdersRoot, Body(supplier, new { supplier_catalog_id = catalog, quantity_ordered = 1, unit_price = 1 }));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["lines.0.supplier_catalog_id"], await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task Discounts_CascadeIntoTheNetAmountAndTheTotals()
    {
        var world = await factory.SeedProcurementWorldAsync("PoCascade");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrdersRoot, Body(supplier, new { description = "Bolts", quantity_ordered = 10, unit_price = 100, tax_rate = 10, discount_cascade = new[] { 10, 5 } }));
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var line = Assert.Single(data.GetProperty("lines").EnumerateArray());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("855.00", "85.50", "940.50"), (data.GetProperty("net_amount").GetString(), data.GetProperty("tax_amount").GetString(), data.GetProperty("total_amount").GetString()));
        Assert.Equal(["10.0000", "5.0000"], line.GetProperty("discount_cascade").EnumerateArray().Select(step => step.GetString()));
        Assert.Equal(("14.5000", "85.5000", "100.0000"), (line.GetProperty("discount_percent_effective").GetString(), line.GetProperty("unit_price").GetString(), line.GetProperty("list_unit_price").GetString()));
    }

    [Fact]
    public async Task Discounts_TheSupplierDefaultCascadeAppliesUnlessTheLineNamesItsOwn()
    {
        var world = await factory.SeedProcurementWorldAsync("PoDefaultCascade");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1", configure: s => s.SetMetadata(/*lang=json,strict*/ """{ "default_discount_cascade": [10, 5] }"""));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var inherited = await CreateAndReadLineAsync(http, supplier, new { description = "A", quantity_ordered = 10, unit_price = 100, tax_rate = 0 });
        var own = await CreateAndReadLineAsync(http, supplier, new { description = "B", quantity_ordered = 10, unit_price = 100, tax_rate = 0, discount_cascade = new[] { 20 } });
        var none = await CreateAndReadLineAsync(http, supplier, new { description = "C", quantity_ordered = 10, unit_price = 100, tax_rate = 0, discount_cascade = Array.Empty<int>() });

        Assert.Equal("855.00", inherited.GetProperty("line_net_amount").GetString());
        Assert.Equal("800.00", own.GetProperty("line_net_amount").GetString());
        Assert.Equal(("1000.00", JsonValueKind.Null), (none.GetProperty("line_net_amount").GetString(), none.GetProperty("discount_cascade").ValueKind));
    }

    [Fact]
    public async Task Discounts_StepsOfZeroAreDropped()
    {
        var world = await factory.SeedProcurementWorldAsync("PoZeroStep");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var line = await CreateAndReadLineAsync(http, supplier, new { description = "A", quantity_ordered = 1, unit_price = 100, tax_rate = 0, discount_cascade = new[] { 0, 10 } });

        Assert.Equal(["10.0000"], line.GetProperty("discount_cascade").EnumerateArray().Select(step => step.GetString()));
        Assert.Equal("90.00", line.GetProperty("line_net_amount").GetString());
    }

    [Fact]
    public async Task Lines_ConvertTheOrderedQuantityToTheBaseUnit()
    {
        var world = await factory.SeedProcurementWorldAsync("PoBaseUnit");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var line = await CreateAndReadLineAsync(http, supplier, new { description = "A", quantity_ordered = 5, unit_price = 10, tax_rate = 0, uom = "BOX", base_uom = "PCE", uom_conversion_factor = 12, unit_weight = 1.5 });

        Assert.Equal(("BOX", "PCE", "12.000000", "60.0000"), (line.GetProperty("uom").GetString(), line.GetProperty("base_uom").GetString(), line.GetProperty("uom_conversion_factor").GetString(), line.GetProperty("quantity_base_ordered").GetString()));
    }

    [Fact]
    public async Task PricingPreview_ComputesTheCascadeTheBaseUnitAndTheCompanyCurrency()
    {
        var world = await factory.SeedProcurementWorldAsync("PoPreview");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{OrdersRoot}/pricing-preview", new { quantity = 10, unit_price = 100, discount_cascade = new[] { 10, 5 }, tax_rate = 10, uom_conversion_factor = 2, exchange_rate = 1.5 });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["10.0000", "5.0000"], data.GetProperty("discount_cascade").EnumerateArray().Select(step => step.GetString()));
        Assert.Equal(("14.5000", "85.5000", "855.00", "85.50", "940.50"), (data.GetProperty("effective_discount_percent").GetString(), data.GetProperty("net_unit_price").GetString(), data.GetProperty("line_net_amount").GetString(), data.GetProperty("line_tax_amount").GetString(), data.GetProperty("line_total_amount").GetString()));
        Assert.Equal(("20.0000", "42.750000", "1282.50"), (data.GetProperty("quantity_base").GetString(), data.GetProperty("net_price_per_base_unit").GetString(), data.GetProperty("line_net_amount_company_currency").GetString()));
    }

    [Fact]
    public async Task PricingPreview_AppliesTheDefaultsAndSavesNothing()
    {
        var world = await factory.SeedProcurementWorldAsync("PoPreviewDefaults");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await PostPreviewAsync(http, new { quantity = "1.5", unit_price = "2" });
        var list = await http.ReadDataAsync(OrdersRoot);

        Assert.Equal((0, "0.0000", "2.0000", "3.00", "0.00", "3.00"), (data.GetProperty("discount_cascade").GetArrayLength(), data.GetProperty("effective_discount_percent").GetString(), data.GetProperty("net_unit_price").GetString(), data.GetProperty("line_net_amount").GetString(), data.GetProperty("line_tax_amount").GetString(), data.GetProperty("line_total_amount").GetString()));
        Assert.Equal(("1.5000", "2.000000", "3.00"), (data.GetProperty("quantity_base").GetString(), data.GetProperty("net_price_per_base_unit").GetString(), data.GetProperty("line_net_amount_company_currency").GetString()));
        Assert.Equal(0, list.GetArrayLength());
    }

    [Fact]
    public async Task PricingPreview_RejectsInvalidPayloadsWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("PoPreviewBad");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{OrdersRoot}/pricing-preview";

        using var empty = await http.PostAsJsonAsync(path, new { });
        using var ranges = await http.PostAsJsonAsync(path, new { quantity = 0, unit_price = -1, uom_conversion_factor = 0, exchange_rate = 0, tax_rate = 101 });
        using var cascade = await http.PostAsJsonAsync(path, new { quantity = 1, unit_price = 1, discount_cascade = new[] { 5, 101, -1 } });
        using var types = await http.PostAsJsonAsync(path, new { quantity = "x", unit_price = true, discount_cascade = new object[] { 1, "x" } });
        using var notAList = await http.PostAsJsonAsync(path, new { quantity = 1, unit_price = 1, discount_cascade = "10" });

        Assert.Equal(["quantity", "unit_price"], await empty.ErrorKeysAsync());
        Assert.Equal(["exchange_rate", "quantity", "tax_rate", "unit_price", "uom_conversion_factor"], await ranges.ErrorKeysAsync());
        Assert.Equal(["discount_cascade.1", "discount_cascade.2"], await cascade.ErrorKeysAsync());
        Assert.Equal(["discount_cascade.1", "quantity", "unit_price"], await types.ErrorKeysAsync());
        Assert.Equal(["discount_cascade"], await notAList.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
    }

    [Fact]
    public async Task Supplier_ThatCannotBeOrderedFrom_IsRejectedWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("PoEligibility");
        var blocked = await factory.AddSupplierAsync(world.Tenant, "BLK", configure: s => s.ChangeStatus("blocked"));
        var suspended = await factory.AddSupplierAsync(world.Tenant, "SUS", configure: s => s.ChangeStatus("suspended"));
        var locked = await factory.AddSupplierAsync(world.Tenant, "LCK", configure: s => s.SetLocked(locked: true));
        var unqualified = await factory.AddSupplierAsync(world.Tenant, "UNQ", configure: s => s.Qualify(SupplierQualificationStatuses.Disqualified, reviewDate: null, DateOnly.FromDateTime(DateTime.UtcNow)));
        var expired = await factory.AddSupplierAsync(world.Tenant, "EXP");
        await factory.AddSupplierDocumentAsync(world.Tenant, expired, "DURC", DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-5), mandatory: true);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var blockedResponse = await http.PostAsJsonAsync(OrdersRoot, ValidOrderBody(blocked));
        using var suspendedResponse = await http.PostAsJsonAsync(OrdersRoot, ValidOrderBody(suspended));
        using var lockedResponse = await http.PostAsJsonAsync(OrdersRoot, ValidOrderBody(locked));
        using var unqualifiedResponse = await http.PostAsJsonAsync(OrdersRoot, ValidOrderBody(unqualified));
        using var expiredResponse = await http.PostAsJsonAsync(OrdersRoot, ValidOrderBody(expired));
        var list = await http.ReadDataAsync(OrdersRoot);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, blockedResponse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, suspendedResponse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lockedResponse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unqualifiedResponse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, expiredResponse.StatusCode);
        Assert.Equal(["supplier_id"], await blockedResponse.ErrorKeysAsync());
        Assert.Equal(["supplier_id"], await unqualifiedResponse.ErrorKeysAsync());
        Assert.Equal(["supplier_id"], await expiredResponse.ErrorKeysAsync());
        Assert.Equal(0, list.GetArrayLength());
    }

    [Theory]
    [InlineData("conditional")]
    [InlineData("preferred")]
    public async Task Supplier_WithAnOrderableQualification_CanBeOrderedFrom(string qualification)
    {
        var world = await factory.SeedProcurementWorldAsync("PoQualified");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1", configure: s => s.Qualify(qualification, reviewDate: null, DateOnly.FromDateTime(DateTime.UtcNow)));
        await factory.AddSupplierDocumentAsync(world.Tenant, supplier, "DURC", DateOnly.FromDateTime(DateTime.UtcNow).AddDays(30), mandatory: true);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrdersRoot, ValidOrderBody(supplier));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task OrderOnAnAgreement_IsABlanketReleaseThatConsumesTheAgreement()
    {
        var world = await factory.SeedProcurementWorldAsync("PoAgreement");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, configure: c =>
        {
            c.ChangeStatus("active");
            c.SetAmounts(1000m, 0m, null);
        });
        var line = await factory.AddContractLineAsync(world.Tenant, contract, configure: l => l.SetCommittedQuantity(100m));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrdersRoot, new { supplier_id = supplier, supplier_contract_id = contract, order_type = "standard", order_date = DateText(0), expected_delivery_date = DateText(10), lines = new[] { new { supplier_contract_line_id = line, quantity_ordered = 5 } } });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var stored = Assert.Single(data.GetProperty("lines").EnumerateArray());
        var usage = await factory.ContractUsageAsync(contract, line);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("blanket_release", contract.ToString(), "50.00", "11.00", "61.00"), (data.GetProperty("order_type").GetString(), data.GetProperty("supplier_contract_id").GetString(), data.GetProperty("net_amount").GetString(), data.GetProperty("tax_amount").GetString(), data.GetProperty("total_amount").GetString()));
        Assert.Equal((line.ToString(), "10.0000", "Bolts"), (stored.GetProperty("supplier_contract_line_id").GetString(), stored.GetProperty("unit_price").GetString(), stored.GetProperty("description").GetString()));
        Assert.Equal((50m, 5m), usage);
    }

    [Fact]
    public async Task OrderOnAnAgreement_CannotExceedTheRemainingQuantity()
    {
        var world = await factory.SeedProcurementWorldAsync("PoAgreementQty");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, configure: c => c.ChangeStatus("active"));
        var line = await factory.AddContractLineAsync(world.Tenant, contract, configure: l => l.SetCommittedQuantity(5m));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrdersRoot, AgreementBody(supplier, contract, line, quantity: 6));
        var usage = await factory.ContractUsageAsync(contract, line);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["lines.0.supplier_contract_line_id"], await response.ErrorKeysAsync());
        Assert.Equal((0m, 0m), usage);
    }

    [Fact]
    public async Task OrderOnAnAgreement_CannotExceedTheRemainingAmount()
    {
        var world = await factory.SeedProcurementWorldAsync("PoAgreementAmount");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, configure: c =>
        {
            c.ChangeStatus("active");
            c.SetAmounts(40m, 0m, null);
        });
        var line = await factory.AddContractLineAsync(world.Tenant, contract);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrdersRoot, AgreementBody(supplier, contract, line, quantity: 5));
        var usage = await factory.ContractUsageAsync(contract, line);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["supplier_contract_id"], await response.ErrorKeysAsync());
        Assert.Equal((0m, 0m), usage);
    }

    [Fact]
    public async Task OrderOnAnAgreement_TheAgreementMustBeUsableAndOwnTheLines()
    {
        var world = await factory.SeedProcurementWorldAsync("PoAgreementRules");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var other = await factory.AddSupplierAsync(world.Tenant, "SUP-2");
        var active = await factory.AddContractAsync(world.Tenant, supplier, "ACTIVE", configure: c => c.ChangeStatus("active"));
        var activeLine = await factory.AddContractLineAsync(world.Tenant, active);
        var draft = await factory.AddContractAsync(world.Tenant, supplier, "DRAFT");
        var future = await factory.AddContractAsync(world.Tenant, supplier, "FUTURE", startOffset: 5, configure: c => c.ChangeStatus("active"));
        var foreignSupplier = await factory.AddContractAsync(world.Tenant, other, "OTHER", configure: c => c.ChangeStatus("active"));
        var otherLine = await factory.AddContractLineAsync(world.Tenant, foreignSupplier);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var notActive = await http.PostAsJsonAsync(OrdersRoot, AgreementBody(supplier, draft, activeLine, quantity: 1));
        using var notStarted = await http.PostAsJsonAsync(OrdersRoot, AgreementBody(supplier, future, activeLine, quantity: 1));
        using var wrongSupplier = await http.PostAsJsonAsync(OrdersRoot, AgreementBody(supplier, foreignSupplier, otherLine, quantity: 1));
        using var wrongLine = await http.PostAsJsonAsync(OrdersRoot, AgreementBody(supplier, active, otherLine, quantity: 1));
        using var noAgreement = await http.PostAsJsonAsync(OrdersRoot, Body(supplier, new { supplier_contract_line_id = activeLine, quantity_ordered = 1 }));

        Assert.Equal(["supplier_contract_id"], await notActive.ErrorKeysAsync());
        Assert.Equal(["supplier_contract_id"], await notStarted.ErrorKeysAsync());
        Assert.Equal(["supplier_contract_id"], await wrongSupplier.ErrorKeysAsync());
        Assert.Equal(["lines.0.supplier_contract_line_id"], await wrongLine.ErrorKeysAsync());
        Assert.Equal(["lines.0.supplier_contract_line_id"], await noAgreement.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notActive.StatusCode);
    }

    [Fact]
    public async Task OrderOnAnAgreement_UpdatingTheLinesAdjustsTheConsumption()
    {
        var world = await factory.SeedProcurementWorldAsync("PoAgreementUpdate");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, configure: c => c.ChangeStatus("active"));
        var line = await factory.AddContractLineAsync(world.Tenant, contract, configure: l => l.SetCommittedQuantity(10m));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateProcurementOrderAsync(AgreementBody(supplier, contract, line, quantity: 5));
        var created = await factory.ContractUsageAsync(contract, line);

        using var smaller = await http.PutAsJsonAsync($"{OrdersRoot}/{id}", new { lines = new[] { new { supplier_contract_line_id = line, quantity_ordered = 3 } } });
        var reduced = await factory.ContractUsageAsync(contract, line);
        using var tooMuch = await http.PutAsJsonAsync($"{OrdersRoot}/{id}", new { lines = new[] { new { supplier_contract_line_id = line, quantity_ordered = 11 } } });
        var unchanged = await factory.ContractUsageAsync(contract, line);

        Assert.Equal((50m, 5m), created);
        Assert.Equal(HttpStatusCode.OK, smaller.StatusCode);
        Assert.Equal((30m, 3m), reduced);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal((30m, 3m), unchanged);
    }

    [Fact]
    public async Task OrderOnAnAgreement_DeletingTheDraftReleasesTheAgreement()
    {
        var world = await factory.SeedProcurementWorldAsync("PoAgreementDelete");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, configure: c => c.ChangeStatus("active"));
        var line = await factory.AddContractLineAsync(world.Tenant, contract, configure: l => l.SetCommittedQuantity(10m));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateProcurementOrderAsync(AgreementBody(supplier, contract, line, quantity: 5));

        using var delete = await http.DeleteAsync($"{OrdersRoot}/{id}");
        var usage = await factory.ContractUsageAsync(contract, line);

        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        Assert.Equal((0m, 0m), usage);
    }

    private static object Body(Guid supplier, object line) => new
    {
        supplier_id = supplier,
        order_date = DateText(0),
        expected_delivery_date = DateText(10),
        lines = new[] { line },
    };

    private static object AgreementBody(Guid supplier, Guid contract, Guid line, int quantity) => new
    {
        supplier_id = supplier,
        supplier_contract_id = contract,
        order_date = DateText(0),
        expected_delivery_date = DateText(10),
        lines = new[] { new { supplier_contract_line_id = line, quantity_ordered = quantity } },
    };

    private static async Task<JsonElement> CreateAndReadLineAsync(HttpClient http, Guid supplier, object line)
    {
        using var response = await http.PostAsJsonAsync(OrdersRoot, Body(supplier, line));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        return Assert.Single(data.GetProperty("lines").EnumerateArray()).Clone();
    }

    private static async Task<JsonElement> PostPreviewAsync(HttpClient http, object body)
    {
        using var response = await http.PostAsJsonAsync($"{OrdersRoot}/pricing-preview", body);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
