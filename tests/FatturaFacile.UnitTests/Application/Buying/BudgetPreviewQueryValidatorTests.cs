// <copyright file="BudgetPreviewQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class BudgetPreviewQueryValidatorTests
{
    [Fact]
    public void Validate_AValidPreviewPasses() =>
        Assert.True(Validate(new BudgetPreviewQuery { Lines = Lines(Line(1m, 10m)) }).IsValid);

    [Fact]
    public void Validate_LinesAreRequired()
    {
        var missing = Validate(new BudgetPreviewQuery());
        var empty = Validate(new BudgetPreviewQuery { Lines = Lines() });

        Assert.Equal("The lines field is required.", Assert.Single(missing.Errors).ErrorMessage);
        Assert.Equal("The lines field must have at least 1 items.", Assert.Single(empty.Errors).ErrorMessage);
    }

    [Theory]
    [InlineData("CHF", true)]
    [InlineData("EUR", true)]
    [InlineData("USD", false)]
    [InlineData("eur", false)]
    public void Validate_TheCurrencyIsChfOrEur(string currency, bool valid) =>
        Assert.Equal(valid, Validate(new BudgetPreviewQuery { Currency = new Optional<string?>(currency), Lines = Lines(Line(1m, 1m)) }).IsValid);

    [Theory]
    [InlineData(1999, false)]
    [InlineData(2000, true)]
    [InlineData(2100, true)]
    [InlineData(2101, false)]
    public void Validate_TheFiscalYearIsBetween2000And2100(int year, bool valid) =>
        Assert.Equal(valid, Validate(new BudgetPreviewQuery { FiscalYear = new Optional<int?>(year), Lines = Lines(Line(1m, 1m)) }).IsValid);

    [Theory]
    [InlineData(0, 1, false)]
    [InlineData(-1, 1, false)]
    [InlineData(1, -0.01, false)]
    [InlineData(1, 0, true)]
    public void Validate_TheLinesNeedAPositiveQuantityAndANonNegativePrice(double quantity, double price, bool valid) =>
        Assert.Equal(valid, Validate(new BudgetPreviewQuery { Lines = Lines(Line(Math.Round((decimal)quantity, 8, MidpointRounding.ToEven), Math.Round((decimal)price, 8, MidpointRounding.ToEven))) }).IsValid);

    [Fact]
    public void Validate_ALineWithoutQuantityOrPriceIsRefused()
    {
        var line = new RequisitionLineInput(null, null, null, null, "Item", null, null, null, null, null);

        Assert.False(Validate(new BudgetPreviewQuery { Lines = Lines(line) }).IsValid);
    }

    private static FluentValidation.Results.ValidationResult Validate(BudgetPreviewQuery query) =>
        new BudgetPreviewQueryValidator().Validate(query);

    private static Optional<IReadOnlyList<RequisitionLineInput>?> Lines(params RequisitionLineInput[] inputs) => new(inputs);

    private static RequisitionLineInput Line(decimal quantity, decimal price) =>
        new(null, null, null, null, "Item", quantity, "PCS", price, null, null);
}
