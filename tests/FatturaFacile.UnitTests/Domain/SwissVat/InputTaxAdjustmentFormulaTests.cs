// <copyright file="InputTaxAdjustmentFormulaTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.UnitTests.Domain.SwissVat;

public sealed class InputTaxAdjustmentFormulaTests
{
    private static readonly InputTaxAdjustmentValues Base = new("autoconsumo", new DateOnly(2026, 3, 1), "movable", "Laptop", null, 1000m, 8.1m, 0, null, 0m, null);

    [Fact]
    public void Compute_ReturnsTheDeductedInputTaxWhenNothingHasAgedAndAllIsPrivate() =>
        Assert.Equal(81m, InputTaxAdjustmentFormula.Compute(Base));

    [Theory]
    [InlineData("autoconsumo", "movable", 2, "48.60")]
    [InlineData("degrassazione", "movable", 5, "0")]
    [InlineData("degrassazione", "movable", 9, "0")]
    [InlineData("autoconsumo", "real_estate", 10, "40.50")]
    [InlineData("autoconsumo", null, 1, "64.80")]
    public void Compute_AgesTheMovableAssetsOverFiveYearsAndRealEstateOverTwenty(string type, string? category, int years, string expected) =>
        Assert.Equal(
            decimal.Parse(expected, CultureInfo.InvariantCulture),
            InputTaxAdjustmentFormula.Compute(Base with { AdjustmentType = type, AssetCategory = category, YearsElapsed = years }));

    [Theory]
    [InlineData("mixed_use_reduction", 40.50)]
    [InlineData("subsidy_reduction", 40.50)]
    public void Compute_AppliesTheRatioWithoutAgeingForTheOtherTypes(string type, double expected) =>
        Assert.Equal(Math.Round((decimal)expected, 8, MidpointRounding.ToEven), InputTaxAdjustmentFormula.Compute(Base with { AdjustmentType = type, YearsElapsed = 4, PrivateOrExemptRatio = 50m }));

    [Fact]
    public void Compute_TreatsMissingYearsAsZero() =>
        Assert.Equal(81m, InputTaxAdjustmentFormula.Compute(Base with { YearsElapsed = null }));

    [Fact]
    public void Compute_IsNullWithoutTheCostOrTheRate()
    {
        Assert.Null(InputTaxAdjustmentFormula.Compute(Base with { OriginalCostChf = null }));
        Assert.Null(InputTaxAdjustmentFormula.Compute(Base with { OriginalVatRate = null }));
    }

    [Fact]
    public void Compute_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => InputTaxAdjustmentFormula.Compute(null!));
}
