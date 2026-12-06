// <copyright file="PurchaseOrderLineValidationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseOrderLineValidationTests : IDisposable
{
    private const string QuantityKey = "lines.0.quantity_ordered";
    private const string UnitPriceKey = "lines.0.unit_price";
    private const string UnitWeightKey = "lines.0.unit_weight";
    private const string CascadeKey = "lines.0.discount_cascade";
    private const string FactorKey = "lines.0.uom_conversion_factor";
    private const string TaxRateKey = "lines.0.tax_rate";
    private const string DecimalsFour = "0-4 decimal places.";

    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void Limits_MatchTheContract() => Assert.Equal((255, 20), (PurchaseOrderLineValidation.DescriptionMaxLength, PurchaseOrderLineValidation.UomMaxLength));

    [Fact]
    public async Task Line_AcceptsAFullyPopulatedLine()
    {
        var line = new PurchaseOrderLineInput
        {
            Description = new string('d', 255),
            QuantityOrdered = 1.2345m,
            UnitPrice = 12.3456m,
            Uom = new string('u', 20),
            TaxRate = 8.1m,
            SupplierCatalogId = Guid.NewGuid(),
            SupplierContractLineId = Guid.NewGuid(),
            BaseUom = new string('b', 20),
            UomConversionFactor = 1.123456m,
            DiscountCascade = [20m, 10m, 5m, 0m, 0m, 100m],
            UnitWeight = 0.5m,
            ExpectedDeliveryDate = new DateOnly(2026, 12, 20),
        };

        var errors = await ValidateAsync(line);

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Line_RequiresTheQuantity()
    {
        var errors = await ValidateAsync(new PurchaseOrderLineInput());

        Assert.Equal(["The lines.0.quantity ordered field is required."], errors[QuantityKey]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Line_RejectsAQuantityThatIsNotPositive(int quantity)
    {
        var errors = await ValidateAsync(new PurchaseOrderLineInput { QuantityOrdered = quantity });

        Assert.Equal(["The lines.0.quantity ordered field must be greater than 0."], errors[QuantityKey]);
    }

    [Fact]
    public async Task Line_RejectsAQuantityWithMoreThanFourDecimals()
    {
        var errors = await ValidateAsync(new PurchaseOrderLineInput { QuantityOrdered = 1.12345m });

        Assert.Equal(["The lines.0.quantity ordered field must have " + DecimalsFour], errors[QuantityKey]);
    }

    [Fact]
    public async Task Line_RejectsANegativeUnitPrice()
    {
        var errors = await ValidateAsync(Line() with { UnitPrice = -1m });

        Assert.Equal(["The lines.0.unit price field must be at least 0."], errors[UnitPriceKey]);
    }

    [Fact]
    public async Task Line_RejectsAUnitPriceWithMoreThanFourDecimals()
    {
        var errors = await ValidateAsync(Line() with { UnitPrice = 1.12345m });

        Assert.Equal(["The lines.0.unit price field must have " + DecimalsFour], errors[UnitPriceKey]);
    }

    [Fact]
    public async Task Line_AcceptsAZeroUnitPriceAndAMissingOne()
    {
        var zero = await ValidateAsync(Line() with { UnitPrice = 0m });
        var missing = await ValidateAsync(Line() with { UnitPrice = null });

        Assert.Empty(zero);
        Assert.Empty(missing);
    }

    [Fact]
    public async Task Line_RejectsANegativeUnitWeight()
    {
        var errors = await ValidateAsync(Line() with { UnitWeight = -0.5m });

        Assert.Equal(["The lines.0.unit weight field must be at least 0."], errors[UnitWeightKey]);
    }

    [Fact]
    public async Task Line_RejectsAUnitWeightWithMoreThanFourDecimals()
    {
        var errors = await ValidateAsync(Line() with { UnitWeight = 0.12345m });

        Assert.Equal(["The lines.0.unit weight field must have " + DecimalsFour], errors[UnitWeightKey]);
    }

    [Fact]
    public async Task Line_RejectsADescriptionOfMoreThanTwoHundredFiftyFiveCharacters()
    {
        var errors = await ValidateAsync(Line() with { Description = new string('d', 256) });

        Assert.Equal(["The lines.0.description field must not be greater than 255 characters."], errors["lines.0.description"]);
    }

    [Fact]
    public async Task Line_RejectsAUomOfMoreThanTwentyCharacters()
    {
        var errors = await ValidateAsync(Line() with { Uom = new string('u', 21) });

        Assert.Equal(["The lines.0.uom field must not be greater than 20 characters."], errors["lines.0.uom"]);
    }

    [Fact]
    public async Task Line_RejectsABaseUomOfMoreThanTwentyCharacters()
    {
        var errors = await ValidateAsync(Line() with { BaseUom = new string('b', 21) });

        Assert.Equal(["The lines.0.base uom field must not be greater than 20 characters."], errors["lines.0.base_uom"]);
    }

    [Fact]
    public async Task Line_RejectsACascadeOfMoreThanSixSteps()
    {
        var errors = await ValidateAsync(Line() with { DiscountCascade = [1m, 1m, 1m, 1m, 1m, 1m, 1m] });

        Assert.Equal(["The lines.0.discount cascade field must not have more than 6 items."], errors[CascadeKey]);
    }

    [Fact]
    public async Task Line_RejectsANegativeCascadeStep()
    {
        var errors = await ValidateAsync(Line() with { DiscountCascade = [10m, -1m] });

        Assert.Equal(["The lines.0.discount cascade.1 field must be at least 0."], errors["lines.0.discount_cascade.1"]);
    }

    [Fact]
    public async Task Line_RejectsACascadeStepAboveOneHundred()
    {
        var errors = await ValidateAsync(Line() with { DiscountCascade = [100.01m] });

        Assert.Equal(["The lines.0.discount cascade.0 field must not be greater than 100."], errors["lines.0.discount_cascade.0"]);
    }

    [Fact]
    public async Task Line_AcceptsAnEmptyCascade()
    {
        var errors = await ValidateAsync(Line() with { DiscountCascade = [] });

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Line_RejectsAConversionFactorThatIsNotPositive(int factor)
    {
        var errors = await ValidateAsync(Line() with { UomConversionFactor = factor });

        Assert.Equal(["The lines.0.uom conversion factor field must be greater than 0."], errors[FactorKey]);
    }

    [Fact]
    public async Task Line_RejectsAConversionFactorWithMoreThanSixDecimals()
    {
        var errors = await ValidateAsync(Line() with { UomConversionFactor = 1.1234567m });

        Assert.Equal(["The lines.0.uom conversion factor field must have 0-6 decimal places."], errors[FactorKey]);
    }

    [Fact]
    public async Task Line_RejectsANegativeTaxRate()
    {
        var errors = await ValidateAsync(Line() with { TaxRate = -1m });

        Assert.Equal(["The lines.0.tax rate field must be at least 0."], errors[TaxRateKey]);
    }

    [Fact]
    public async Task Line_RejectsATaxRateAboveOneHundred()
    {
        var errors = await ValidateAsync(Line() with { TaxRate = 100.5m });

        Assert.Equal(["The lines.0.tax rate field must not be greater than 100."], errors[TaxRateKey]);
    }

    [Fact]
    public async Task Line_RejectsATaxRateWithMoreThanTwoDecimals()
    {
        var errors = await ValidateAsync(Line() with { TaxRate = 8.123m });

        Assert.Equal(["The lines.0.tax rate field must have 0-2 decimal places."], errors[TaxRateKey]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public async Task Line_AcceptsTheTaxRateBounds(int rate)
    {
        var errors = await ValidateAsync(Line() with { TaxRate = rate });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Line_ReportsEachLineOnItsOwnIndex()
    {
        var input = PurchaseOrderInputs.Valid(_harness.AddSupplier().Id) with
        {
            Lines = PurchaseOrderInputs.Lines(new PurchaseOrderLineInput { QuantityOrdered = 0m }, Line(), new PurchaseOrderLineInput { TaxRate = 101m }),
        };

        var errors = await _harness.ValidateAsync(new CreateProcurementOrderCommand(input));

        Assert.Equal(["lines.0.quantity_ordered", "lines.2.quantity_ordered", "lines.2.tax_rate"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Validate_RejectsNullArguments()
    {
        var context = new ValidationContext<object>(new object());

        _ = Assert.Throws<ArgumentNullException>(() => PurchaseOrderLineValidation.Validate(null!, context));
        _ = Assert.Throws<ArgumentNullException>(() => PurchaseOrderLineValidation.Validate<object>([], null!));
    }

    private static PurchaseOrderLineInput Line() => PurchaseOrderInputs.ValidLine();

    private async Task<IReadOnlyDictionary<string, string[]>> ValidateAsync(PurchaseOrderLineInput line)
    {
        var input = PurchaseOrderInputs.Valid(_harness.AddSupplier().Id) with { Lines = PurchaseOrderInputs.Lines(line) };
        return await _harness.ValidateAsync(new CreateProcurementOrderCommand(input));
    }
}
