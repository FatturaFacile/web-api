// <copyright file="PurchaseOrderLineWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.ProcurementOrderFixtures;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseOrderLineWriterTests : IDisposable
{
    private const string CascadeKeyJson = /*lang=json,strict*/ """{"default_discount_cascade":[10,10]}""";
    private const string ContractLineField = "lines.0.supplier_contract_line_id";

    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Write_UsesThePriceOfTheRequestAndTheDefaults()
    {
        var (supplier, order) = Order();

        await Writer().WriteAsync(order, supplier, contract: null, [Line(10m, 5m)], CancellationToken.None);

        var line = Assert.Single(_harness.Repository<PurchaseOrderLine>().Items);
        Assert.Equal((1, "Bolts", 10m, "PCE", "PCE", 1m, 22m), (line.LineNumber, line.Description, line.QuantityBaseOrdered, line.Uom, line.BaseUom, line.UomConversionFactor, line.TaxRate));
        Assert.Equal((5m, 50m, 11m, 61m), (line.UnitPrice, line.LineNetAmount, line.LineTaxAmount, line.LineTotalAmount));
        Assert.Null(line.ListUnitPrice);
        Assert.Null(line.DiscountCascade);
        Assert.Equal((50m, 11m, 61m), (order.TotalNet, order.TotalTax, order.TotalGross));
    }

    [Fact]
    public async Task Write_WithoutLinesResetsTheTotals()
    {
        var (supplier, order) = Order();
        order.SetTotals(10m, 2m, 12m);

        await Writer().WriteAsync(order, supplier, contract: null, [], CancellationToken.None);

        Assert.Empty(_harness.Repository<PurchaseOrderLine>().Items);
        Assert.Equal(0m, order.TotalGross);
    }

    [Fact]
    public async Task Write_TakesUomWeightFactorAndTaxFromTheRequest()
    {
        var (supplier, order) = Order();
        var day = TestDays.Of("2026-12-15");
        var first = new PurchaseOrderLineInput
        {
            Description = "Crate",
            QuantityOrdered = 2m,
            UnitPrice = 100m,
            Uom = " box ",
            BaseUom = "pce",
            UomConversionFactor = 12m,
            TaxRate = 4m,
            UnitWeight = 1.5m,
            ExpectedDeliveryDate = day,
        };
        var second = new PurchaseOrderLineInput { Description = "Rope", QuantityOrdered = 1m, UnitPrice = 3m, Uom = "KG" };

        await Writer().WriteAsync(order, supplier, contract: null, [first, second], CancellationToken.None);

        var lines = _harness.Repository<PurchaseOrderLine>().Items.OrderBy(l => l.LineNumber).ToList();
        Assert.Equal(("box", "pce", 24m, 4m, 1.5m, day), (lines[0].Uom, lines[0].BaseUom, lines[0].QuantityBaseOrdered, lines[0].TaxRate, lines[0].UnitWeight, lines[0].ExpectedDeliveryDate));
        Assert.Equal(("KG", "KG", 2), (lines[1].Uom, lines[1].BaseUom, lines[1].LineNumber));
    }

    [Fact]
    public async Task Write_RejectsAConversionFactorOfZero()
    {
        var (supplier, order) = Order();
        var input = Line(1m, 1m) with { UomConversionFactor = 0m };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().WriteAsync(order, supplier, contract: null, [input], CancellationToken.None));

        Assert.Contains("uom_conversion_factor", error.Errors.Keys);
    }

    [Fact]
    public async Task Write_RejectsAProjectTheCompanyDoesNotHave()
    {
        var (supplier, order) = Order();
        _harness.Projects.AcceptAll = false;
        var input = Line(1m, 1m) with { ProjectId = Guid.NewGuid() };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().WriteAsync(order, supplier, contract: null, [input], CancellationToken.None));

        Assert.Contains("lines.0.project_id", error.Errors.Keys);
    }

    [Fact]
    public async Task Write_PricesFromTheCatalogueListOfTheOrderCurrency()
    {
        var (supplier, order) = Order();
        var catalog = _harness.AddCatalog(supplier.Id, "PN-1", "Widget", c => c.SetUom("BOX"));
        _ = _harness.AddPrice(catalog.Id, 7m);
        _ = _harness.AddPrice(catalog.Id, 3m, currency: "USD");
        var input = new PurchaseOrderLineInput { QuantityOrdered = 2m, SupplierCatalogId = catalog.Id };

        await Writer().WriteAsync(order, supplier, contract: null, [input], CancellationToken.None);

        var line = Assert.Single(_harness.Repository<PurchaseOrderLine>().Items);
        Assert.Equal(("Widget", "BOX", 7m, 14m, 7m), (line.Description, line.Uom, line.UnitPrice, line.LineNetAmount, line.ListUnitPrice));
        Assert.Equal(catalog.Id, line.SupplierCatalogId);
    }

    [Fact]
    public async Task Write_FallsBackToTheItemDescriptionWithoutAnySource()
    {
        var (supplier, order) = Order();
        var input = new PurchaseOrderLineInput { Description = "  ", QuantityOrdered = 1m, UnitPrice = 1m };

        await Writer().WriteAsync(order, supplier, contract: null, [input], CancellationToken.None);

        Assert.Equal("Item", Assert.Single(_harness.Repository<PurchaseOrderLine>().Items).Description);
    }

    [Theory]
    [InlineData("2027-01-01", 1)]
    [InlineData("2026-01-01", 100)]
    public async Task Write_RefusesALineWithoutAPriceWhenNoCataloguePriceApplies(string validFrom, int minQuantity)
    {
        var (supplier, order) = Order();
        var catalog = _harness.AddCatalog(supplier.Id);
        _ = _harness.AddPrice(catalog.Id, 7m, validFrom, minQuantity: minQuantity);
        var input = new PurchaseOrderLineInput { Description = "x", QuantityOrdered = 2m, SupplierCatalogId = catalog.Id };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().WriteAsync(order, supplier, contract: null, [input], CancellationToken.None));

        Assert.Contains("lines.0.unit_price", error.Errors.Keys);
    }

    [Fact]
    public async Task Write_RefusesALineWithoutAnyPriceSource()
    {
        var (supplier, order) = Order();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().WriteAsync(order, supplier, contract: null, [Line(1m), Line(1m, 2m)], CancellationToken.None));

        Assert.Contains("lines.0.unit_price", error.Errors.Keys);
    }

    [Fact]
    public async Task Write_RefusesACatalogueEntryOfAnotherSupplierOrAMissingOne()
    {
        var (supplier, order) = Order();
        var other = _harness.AddOrderableSupplier("SUP-2");
        var foreign = _harness.AddCatalog(other.Id);
        var ofOther = new PurchaseOrderLineInput { QuantityOrdered = 1m, UnitPrice = 1m, SupplierCatalogId = foreign.Id };
        var missing = new PurchaseOrderLineInput { QuantityOrdered = 1m, UnitPrice = 1m, SupplierCatalogId = Guid.NewGuid() };

        var first = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().WriteAsync(order, supplier, contract: null, [ofOther], CancellationToken.None));
        var second = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().WriteAsync(order, supplier, contract: null, [missing], CancellationToken.None));

        Assert.Contains("lines.0.supplier_catalog_id", first.Errors.Keys);
        Assert.Contains("lines.0.supplier_catalog_id", second.Errors.Keys);
    }

    [Fact]
    public async Task Write_TakesPriceTaxUomAndDescriptionFromTheAgreementLineAndReleasesTheQuantity()
    {
        var (supplier, order) = Order();
        var catalog = _harness.AddCatalog(supplier.Id, "PN-9", "Catalogue name");
        var contract = ActiveContract(supplier);
        var contractLine = _harness.AddContractLine(contract.Id, "Agreed bolts", 10m, configure: l =>
        {
            l.SetCommittedQuantity(100m);
            l.SetTaxRate(8m);
            l.SetUom("BOX");
            l.SetCatalog(catalog.Id);
        });
        var input = new PurchaseOrderLineInput { QuantityOrdered = 5m, SupplierContractLineId = contractLine.Id };

        await Writer().WriteAsync(order, supplier, contract, [input], CancellationToken.None);

        var line = Assert.Single(_harness.Repository<PurchaseOrderLine>().Items);
        Assert.Equal(("Agreed bolts", "BOX", 10m, 8m, 50m, 4m), (line.Description, line.Uom, line.UnitPrice, line.TaxRate, line.LineNetAmount, line.LineTaxAmount));
        Assert.Equal((catalog.Id, contractLine.Id), (line.SupplierCatalogId, line.SupplierContractLineId));
        Assert.Equal((5m, 50m), (contractLine.ReleasedQuantity, contract.ConsumedAmount));
    }

    [Fact]
    public async Task Write_PrefersTheRequestPriceOverTheAgreementAndKeepsTheCatalogueListPrice()
    {
        var (supplier, order) = Order();
        var catalog = _harness.AddCatalog(supplier.Id, "PN-9", "Catalogue name");
        _ = _harness.AddPrice(catalog.Id, 4m);
        var contract = ActiveContract(supplier);
        var contractLine = _harness.AddContractLine(contract.Id, "Agreed bolts", 10m);
        var input = new PurchaseOrderLineInput { Description = "Mine", QuantityOrdered = 1m, SupplierCatalogId = catalog.Id, SupplierContractLineId = contractLine.Id, UnitPrice = 9m };

        await Writer().WriteAsync(order, supplier, contract, [input], CancellationToken.None);

        var line = Assert.Single(_harness.Repository<PurchaseOrderLine>().Items);
        Assert.Equal(("Mine", 9m, 4m), (line.Description, line.UnitPrice, line.ListUnitPrice));
    }

    [Fact]
    public async Task Write_RefusesAnAgreementLineOfAnotherAgreementAMissingOneOrNoAgreement()
    {
        var (supplier, order) = Order();
        var contract = ActiveContract(supplier);
        var other = _harness.AddContract(supplier.Id, "C-2");
        var foreign = _harness.AddContractLine(other.Id);
        var ofOther = new PurchaseOrderLineInput { QuantityOrdered = 1m, SupplierContractLineId = foreign.Id };
        var missing = new PurchaseOrderLineInput { QuantityOrdered = 1m, SupplierContractLineId = Guid.NewGuid() };

        var first = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().WriteAsync(order, supplier, contract, [ofOther], CancellationToken.None));
        var second = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().WriteAsync(order, supplier, contract, [missing], CancellationToken.None));
        var third = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().WriteAsync(order, supplier, contract: null, [ofOther], CancellationToken.None));

        Assert.All([first, second, third], e => Assert.Contains(ContractLineField, e.Errors.Keys));
    }

    [Theory]
    [InlineData("2027-01-01", null)]
    [InlineData("2026-01-01", "2026-11-30")]
    public async Task Write_RefusesAnAgreedPriceThatIsNotValidOnTheOrderDate(string validFrom, string? validTo)
    {
        var (supplier, order) = Order();
        var contract = ActiveContract(supplier);
        var contractLine = _harness.AddContractLine(contract.Id, validFrom: validFrom, configure: l => l.SetPriceValidTo(validTo is null ? null : TestDays.Of(validTo)));
        var input = new PurchaseOrderLineInput { QuantityOrdered = 1m, SupplierContractLineId = contractLine.Id };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().WriteAsync(order, supplier, contract, [input], CancellationToken.None));

        Assert.Contains("not valid on the order date", Assert.Single(error.Errors[ContractLineField]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Write_RefusesMoreThanTheRemainingQuantityOfTheAgreementLine()
    {
        var (supplier, order) = Order();
        var contract = ActiveContract(supplier);
        var contractLine = _harness.AddContractLine(contract.Id, configure: l => l.SetCommittedQuantity(10m));
        var input = new PurchaseOrderLineInput { QuantityOrdered = 11m, SupplierContractLineId = contractLine.Id };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().WriteAsync(order, supplier, contract, [input], CancellationToken.None));

        Assert.Contains("remaining quantity", Assert.Single(error.Errors[ContractLineField]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Write_RefusesAnOrderThatExceedsTheAgreementAmount()
    {
        var (supplier, order) = Order();
        var contract = ActiveContract(supplier);
        contract.SetAmounts(100m, 60m, null);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().WriteAsync(order, supplier, contract, [Line(5m, 10m)], CancellationToken.None));

        Assert.Contains("supplier_contract_id", error.Errors.Keys);
        Assert.Equal(60m, contract.ConsumedAmount);
    }

    [Fact]
    public async Task Write_AnAgreementWithoutACommittedAmountHasNoCeiling()
    {
        var (supplier, order) = Order();
        var contract = ActiveContract(supplier);

        await Writer().WriteAsync(order, supplier, contract, [Line(5m, 10m)], CancellationToken.None);

        Assert.Equal(50m, contract.ConsumedAmount);
    }

    [Fact]
    public async Task Write_AppliesTheDiscountCascadeOfTheLine()
    {
        var (supplier, order) = Order();
        var input = Line(10m, 100m) with { DiscountCascade = [20m, 10m, 0m, 5m] };

        await Writer().WriteAsync(order, supplier, contract: null, [input], CancellationToken.None);

        var line = Assert.Single(_harness.Repository<PurchaseOrderLine>().Items);
        Assert.Equal((684m, 68.4m, 100m, 31.6m), (line.LineNetAmount, line.UnitPrice, line.ListUnitPrice, line.DiscountPercentEffective));
        Assert.Equal("""["20.0000","10.0000","5.0000"]""", line.DiscountCascade);
    }

    [Fact]
    public async Task Write_AppliesTheDefaultCascadeOfTheSupplierUnlessTheLineSendsItsOwn()
    {
        var (supplier, order) = Order();
        supplier.SetMetadata(CascadeKeyJson);

        await Writer().WriteAsync(order, supplier, contract: null, [Line(10m, 10m), Line(10m, 10m) with { DiscountCascade = [] }], CancellationToken.None);

        var lines = _harness.Repository<PurchaseOrderLine>().Items.OrderBy(l => l.LineNumber).ToList();
        Assert.Equal((81m, 100m), (lines[0].LineNetAmount, lines[1].LineNetAmount));
    }

    [Fact]
    public async Task Write_RefusesAnInvalidDiscountStep()
    {
        var (supplier, order) = Order();
        var input = Line(1m, 1m) with { DiscountCascade = [150m] };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().WriteAsync(order, supplier, contract: null, [input], CancellationToken.None));

        Assert.Contains("discount_cascade.0", error.Errors.Keys);
    }

    [Fact]
    public async Task Write_RefusesANonNumericStepOfTheSupplierDefault()
    {
        var (supplier, order) = Order();
        supplier.SetMetadata(/*lang=json,strict*/ """{"default_discount_cascade":["abc",10]}""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().WriteAsync(order, supplier, contract: null, [Line(1m, 1m)], CancellationToken.None));

        Assert.Contains("discount_cascade.0", error.Errors.Keys);
    }

    [Fact]
    public async Task Write_ReplacesTheExistingLinesAndReleasesThenAppliesTheAgreementConsumption()
    {
        var (supplier, order) = Order();
        var contract = ActiveContract(supplier);
        contract.SetAmounts(1000m, 0m, null);
        order.LinkSources(contract.Id, purchaseRequisitionId: null);
        var contractLine = _harness.AddContractLine(contract.Id, configure: l => l.SetCommittedQuantity(100m));
        var first = new PurchaseOrderLineInput { QuantityOrdered = 10m, SupplierContractLineId = contractLine.Id };
        var second = new PurchaseOrderLineInput { QuantityOrdered = 4m, SupplierContractLineId = contractLine.Id };
        await Writer().WriteAsync(order, supplier, contract, [first], CancellationToken.None);

        await Writer().WriteAsync(order, supplier, contract, [second], CancellationToken.None);

        var line = Assert.Single(_harness.Repository<PurchaseOrderLine>().Items);
        Assert.Equal(4m, line.QuantityOrdered);
        Assert.Equal((4m, 40m, 40m), (contractLine.ReleasedQuantity, contract.ConsumedAmount, order.TotalNet));
    }

    [Fact]
    public void DefaultCascadeOf_ReadsTheStepsOfTheMetadata()
    {
        var supplier = _harness.AddSupplier();
        supplier.SetMetadata(/*lang=json,strict*/ """{"default_discount_cascade":[10,"5.5"]}""");

        Assert.Equal([10m, 5.5m], PurchaseOrderLineWriter.DefaultCascadeOf(supplier));
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("not json")]
    [InlineData("[1,2]")]
    [InlineData(/*lang=json,strict*/ """{"default_discount_cascade":"x"}""")]
    public void DefaultCascadeOf_ReturnsNullWithoutAUsableCascade(string metadata)
    {
        var supplier = _harness.AddSupplier();
        supplier.SetMetadata(metadata);

        Assert.Null(PurchaseOrderLineWriter.DefaultCascadeOf(supplier));
    }

    [Fact]
    public void DefaultCascadeOf_MarksTheStepsThatAreNotNumbers()
    {
        var supplier = _harness.AddSupplier();
        supplier.SetMetadata(/*lang=json,strict*/ """{"default_discount_cascade":["abc",null,10]}""");

        Assert.Equal([-1m, -1m, 10m], PurchaseOrderLineWriter.DefaultCascadeOf(supplier));
    }

    [Fact]
    public async Task Write_RejectsNullArguments()
    {
        var (supplier, order) = Order();

        await Assert.ThrowsAsync<ArgumentNullException>(() => Writer().WriteAsync(order: null!, supplier, contract: null, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Writer().WriteAsync(order, supplier: null!, contract: null, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Writer().WriteAsync(order, supplier, contract: null, inputs: null!, CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => PurchaseOrderLineWriter.DefaultCascadeOf(supplier: null!));
    }

    private PurchaseOrderLineWriter Writer() => _harness.Service<PurchaseOrderLineWriter>();

    private (Supplier Supplier, PurchaseOrder Order) Order()
    {
        var supplier = _harness.AddOrderableSupplier();
        return (supplier, _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01"));
    }

    private SupplierContract ActiveContract(Supplier supplier) =>
        _harness.AddContract(supplier.Id, configure: c => c.ChangeStatus(SupplierContractStatuses.Active));
}
