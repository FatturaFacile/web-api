// <copyright file="GetTrialBalanceReportQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetTrialBalanceReportQueryValidatorTests
{
    private readonly LedgerHarness _ledger = new();

    [Fact]
    public async Task Validate_AcceptsACompleteQuery() =>
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid())));

    [Fact]
    public async Task Validate_RequiresTheRange()
    {
        var result = await Validator().ValidateAsync(new GetTrialBalanceReportQuery());

        Assert.Equal(["from", "to"], Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The from field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The to field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_TheEndMustNotPrecedeTheStart()
    {
        var result = await Validator().ValidateAsync(Valid() with { To = new DateOnly(2025, 12, 31) });

        Assert.Equal("The to field must be a date after or equal to from.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Validate_AComparisonRangeNeedsBothDates()
    {
        var onlyTo = await Validator().ValidateAsync(Valid() with { CompareTo = new DateOnly(2025, 12, 31) });
        var onlyFrom = await Validator().ValidateAsync(Valid() with { CompareFrom = new DateOnly(2025, 1, 1) });

        Assert.Equal(["compare_from"], Properties(onlyTo));
        Assert.Equal("The compare from field is required when compare to is present.", Assert.Single(onlyTo.Errors).ErrorMessage);
        Assert.Equal(["compare_to"], Properties(onlyFrom));
        Assert.Equal("The compare to field is required when compare from is present.", Assert.Single(onlyFrom.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Validate_TheComparisonEndMustNotPrecedeItsStart()
    {
        var result = await Validator().ValidateAsync(Valid() with { CompareFrom = new DateOnly(2025, 12, 31), CompareTo = new DateOnly(2025, 1, 1) });

        Assert.Equal("The compare to field must be a date after or equal to compare from.", Assert.Single(result.Errors).ErrorMessage);
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid() with { CompareFrom = new DateOnly(2025, 1, 1), CompareTo = new DateOnly(2025, 1, 1) })));
    }

    [Fact]
    public async Task Validate_TheDimensionsMustExist()
    {
        var unknown = await Validator().ValidateAsync(Valid() with { CostCenterId = Guid.NewGuid(), ProfitCenterId = Guid.NewGuid() });
        var (cost, profit) = (new CostCenter("CC", "Cost"), new ProfitCenter("PC", "Profit"));
        _ledger.CostCenters.Items.Add(cost);
        _ledger.ProfitCenters.Items.Add(profit);

        Assert.Equal(["cost_center_id", "profit_center_id"], Properties(unknown));
        Assert.Contains(unknown.Errors, e => string.Equals(e.ErrorMessage, "The selected cost center id is invalid.", StringComparison.Ordinal));
        Assert.Contains(unknown.Errors, e => string.Equals(e.ErrorMessage, "The selected profit center id is invalid.", StringComparison.Ordinal));
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid() with { CostCenterId = cost.Id, ProfitCenterId = profit.Id })));
    }

    [Theory]
    [InlineData("statutory", true)]
    [InlineData("01", true)]
    [InlineData("tax", true)]
    [InlineData("ifrs", true)]
    [InlineData("management", false)]
    public async Task Validate_TheBookMustBeAccepted(string ledger, bool valid) =>
        Assert.Equal(valid, (await Validator().ValidateAsync(Valid() with { Ledger = ledger })).IsValid);

    [Theory]
    [InlineData(2, true)]
    [InlineData(4, true)]
    [InlineData(3, false)]
    public async Task Validate_TheLayoutHasTwoOrFourColumns(int columns, bool valid) =>
        Assert.Equal(valid, (await Validator().ValidateAsync(Valid() with { Columns = columns })).IsValid);

    [Theory]
    [InlineData("USD", true)]
    [InlineData("US", false)]
    [InlineData("USDX", false)]
    public async Task Validate_ThePresentationCurrencyHasThreeLetters(string currency, bool valid) =>
        Assert.Equal(valid, (await Validator().ValidateAsync(Valid() with { PresentationCurrency = currency })).IsValid);

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static GetTrialBalanceReportQuery Valid() => new() { From = new DateOnly(2026, 1, 1), To = new DateOnly(2026, 12, 31) };

    private GetTrialBalanceReportQueryValidator Validator() => new(_ledger.CostCenters, _ledger.ProfitCenters);
}
