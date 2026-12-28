// <copyright file="ToolVatCalculationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Tools.VatCalculator;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The VAT calculator: rows, totals by rate, extraction from gross amounts and the 0.05 rounding.</summary>
public sealed class ToolVatCalculationTests
{
    /// <summary>VAT is added to net amounts and extracted from gross ones, and net plus VAT is the gross.</summary>
    /// <param name="mode">The mode.</param>
    /// <param name="amount">The amount.</param>
    [Theory]
    [InlineData(VatCalculationModes.Net, "100")]
    [InlineData(VatCalculationModes.Gross, "108.10")]
    public void Row_AddsOrExtracts(string mode, string amount)
    {
        var result = VatCalculation.Calculate(Input(mode, false, new VatRowInput(decimal.Parse(amount, CultureInfo.InvariantCulture), 8.1m)));

        Assert.Equal(new VatRowDto(8.1m, 100m, 8.10m, 108.10m), Assert.Single(result.Rows));
        Assert.Equal("CHF", result.Currency);
        Assert.Equal(108.10m, result.Total);
    }

    /// <summary>The totals of a rate come from the sum of its amounts, not from the rounded rows.</summary>
    [Fact]
    public void Groups_AreComputedOnTheSum()
    {
        var result = VatCalculation.Calculate(Input(VatCalculationModes.Net, false, new VatRowInput(0.06m, 8.1m), new VatRowInput(0.06m, 8.1m), new VatRowInput(10m, 2.6m)));

        Assert.All(result.Rows.Take(2), row => Assert.Equal(0m, row.Vat));
        Assert.Equal([new VatGroupDto(8.1m, 0.12m, 0.01m), new VatGroupDto(2.6m, 10m, 0.26m)], result.Groups);
        Assert.Equal(10.12m, result.Subtotal);
        Assert.Equal(0.27m, result.VatTotal);
    }

    /// <summary>The total is rounded to 0.05 only for Switzerland and only when asked.</summary>
    /// <param name="country">The country.</param>
    /// <param name="cash">Whether rounding is asked.</param>
    /// <param name="rounding">The expected difference.</param>
    [Theory]
    [InlineData("CH", true, "-0.02")]
    [InlineData("CH", false, "0")]
    [InlineData("IT", true, "0")]
    public void Rounding_IsSwissAndOptional(string country, bool cash, string rounding)
    {
        var input = new VatCalculatorInput { Country = country, Mode = VatCalculationModes.Net, CashRounding = cash, Rows = [new VatRowInput(10.01m, 8.1m)] };

        var result = VatCalculation.Calculate(input);

        var difference = decimal.Parse(rounding, CultureInfo.InvariantCulture);
        Assert.Equal(difference, result.Rounding);
        Assert.Equal(10.82m + difference, result.Total);
    }

    /// <summary>Negative amounts, unknown countries and rates above 100 are refused.</summary>
    [Fact]
    public void Validator_RefusesInvalidInput()
    {
        var validator = new CalculateVatQueryValidator();
        var negative = new CalculateVatQuery(Input(VatCalculationModes.Net, false, new VatRowInput(-1m, 8.1m)));
        var rate = new CalculateVatQuery(Input(VatCalculationModes.Net, false, new VatRowInput(1m, 101m)));
        var unknown = new CalculateVatQuery(new VatCalculatorInput { Country = "US", Mode = "other" });

        Assert.False(validator.Validate(negative).IsValid);
        Assert.False(validator.Validate(rate).IsValid);
        Assert.Equal(["country", "mode", "rows"], validator.Validate(unknown).Errors.Select(e => e.PropertyName).Order());
        Assert.True(validator.Validate(new CalculateVatQuery(Input(VatCalculationModes.Gross, false, new VatRowInput(0m, 0m)))).IsValid);
    }

    private static VatCalculatorInput Input(string mode, bool cash, params VatRowInput[] rows) =>
        new() { Country = "CH", Mode = mode, CashRounding = cash, Rows = rows };
}
