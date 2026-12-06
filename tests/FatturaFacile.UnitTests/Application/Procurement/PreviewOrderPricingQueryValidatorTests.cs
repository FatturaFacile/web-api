// <copyright file="PreviewOrderPricingQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PreviewOrderPricingQueryValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Preview_RequiresTheQuantityAndThePrice()
    {
        var errors = await ValidateAsync(new PurchasePricingInput());

        Assert.Equal(["quantity", "unit_price"], errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(["The quantity field is required."], errors["quantity"]);
        Assert.Equal(["The unit price field is required."], errors["unit_price"]);
    }

    [Fact]
    public async Task Preview_TreatsAnExplicitNullAsMissing()
    {
        var errors = await ValidateAsync(new PurchasePricingInput { Quantity = ProcurementOpt.M(null), UnitPrice = ProcurementOpt.M(null) });

        Assert.Equal(["quantity", "unit_price"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Preview_AcceptsAMinimalPayload()
    {
        var errors = await ValidateAsync(Valid());

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Preview_AcceptsAFullPayload()
    {
        var input = Valid() with
        {
            DiscountCascade = Cascade(20m, 10m, 5m),
            UomConversionFactor = ProcurementOpt.M(2.5m),
            ExchangeRate = ProcurementOpt.M(0.95m),
            TaxRate = ProcurementOpt.M(8.1m),
        };

        var errors = await ValidateAsync(input);

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Preview_RejectsAQuantityThatIsNotPositive(int quantity)
    {
        var errors = await ValidateAsync(Valid() with { Quantity = ProcurementOpt.M(quantity) });

        Assert.Equal(["The quantity field must be greater than 0."], errors["quantity"]);
    }

    [Fact]
    public async Task Preview_RejectsANegativeUnitPrice()
    {
        var errors = await ValidateAsync(Valid() with { UnitPrice = ProcurementOpt.M(-0.01m) });

        Assert.Equal(["The unit price field must be at least 0."], errors["unit_price"]);
    }

    [Fact]
    public async Task Preview_AcceptsAZeroUnitPrice()
    {
        var errors = await ValidateAsync(Valid() with { UnitPrice = ProcurementOpt.M(0m) });

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public async Task Preview_RejectsAConversionFactorThatIsNotPositive(int factor)
    {
        var errors = await ValidateAsync(Valid() with { UomConversionFactor = ProcurementOpt.M(factor) });

        Assert.Equal(["The uom conversion factor field must be greater than 0."], errors["uom_conversion_factor"]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public async Task Preview_RejectsAnExchangeRateThatIsNotPositive(int rate)
    {
        var errors = await ValidateAsync(Valid() with { ExchangeRate = ProcurementOpt.M(rate) });

        Assert.Equal(["The exchange rate field must be greater than 0."], errors["exchange_rate"]);
    }

    [Fact]
    public async Task Preview_AcceptsNullOptionalNumbers()
    {
        var input = Valid() with { UomConversionFactor = ProcurementOpt.M(null), ExchangeRate = ProcurementOpt.M(null), TaxRate = ProcurementOpt.M(null) };

        var errors = await ValidateAsync(input);

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public async Task Preview_RejectsATaxRateOutsideZeroAndOneHundred(int rate)
    {
        var errors = await ValidateAsync(Valid() with { TaxRate = ProcurementOpt.M(rate) });

        Assert.Equal(["The tax rate field must be between 0 and 100."], errors["tax_rate"]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public async Task Preview_AcceptsTheTaxRateBounds(int rate)
    {
        var errors = await ValidateAsync(Valid() with { TaxRate = ProcurementOpt.M(rate) });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Preview_RejectsEachCascadeStepOutsideZeroAndOneHundred()
    {
        var errors = await ValidateAsync(Valid() with { DiscountCascade = Cascade(10m, 100.5m, -1m, 100m, 0m) });

        Assert.Equal(["discount_cascade.1", "discount_cascade.2"], errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(["The discount cascade.1 field must be between 0 and 100."], errors["discount_cascade.1"]);
    }

    [Fact]
    public async Task Preview_AcceptsAnEmptyOrNullCascade()
    {
        var empty = await ValidateAsync(Valid() with { DiscountCascade = Cascade() });
        var none = await ValidateAsync(Valid() with { DiscountCascade = new Optional<IReadOnlyList<decimal>?>(null) });

        Assert.Empty(empty);
        Assert.Empty(none);
    }

    private static PurchasePricingInput Valid() => new() { Quantity = ProcurementOpt.M(10m), UnitPrice = ProcurementOpt.M(5m) };

    private static Optional<IReadOnlyList<decimal>?> Cascade(params decimal[] steps) => new(steps);

    private Task<IReadOnlyDictionary<string, string[]>> ValidateAsync(PurchasePricingInput input) =>
        _harness.ValidateAsync(new PreviewOrderPricingQuery(input));
}
