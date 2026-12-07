// <copyright file="PreviewAccrualQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PreviewAccrualQueryValidatorTests
{
    private readonly AccrualHarness _harness = new();

    [Fact]
    public async Task Validate_AcceptsTheRequiredFieldsAndEveryOptionalOne()
    {
        var query = Valid() with { Direction = "cost", AccrualType = AccrualTypes.PrepaidExpense, FiscalYearId = _harness.Journals.Year.Id, Year = 2026 };

        Assert.Empty(Properties(await Validator().ValidateAsync(query)));
    }

    [Fact]
    public async Task Validate_RequiresTheAmountAndTheCompetenceDates() =>
        Assert.Equal(["competence_end_date", "competence_start_date", "total_amount"], Properties(await Validator().ValidateAsync(new PreviewAccrualQuery())));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Validate_RequiresAPositiveAmount(int amount) =>
        Assert.Equal(["total_amount"], Properties(await Validator().ValidateAsync(Valid() with { TotalAmount = amount })));

    [Fact]
    public async Task Validate_KeepsTheAmountWithinTheMaximum() =>
        Assert.Equal(["total_amount"], Properties(await Validator().ValidateAsync(Valid() with { TotalAmount = CreateAccrualCommandValidator.MaxAmount + 1m })));

    [Fact]
    public async Task Validate_TheEndMayEqualTheStartButNotPrecedeIt()
    {
        var day = new DateOnly(2026, 11, 1);

        Assert.Empty(Properties(await Validator().ValidateAsync(Valid() with { CompetenceStartDate = day, CompetenceEndDate = day })));
        Assert.Equal(["competence_end_date"], Properties(await Validator().ValidateAsync(Valid() with { CompetenceStartDate = day, CompetenceEndDate = day.AddDays(-1) })));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownDirectionTypeYearAndFiscalYear()
    {
        var result = await Validator().ValidateAsync(Valid() with { Direction = "both", AccrualType = "other", FiscalYearId = Guid.NewGuid(), Year = 1899 });

        Assert.Equal(["accrual_type", "direction", "fiscal_year_id", "year"], Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The year field must be at least 1900.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_KeepsTheYearBelowTheMaximum()
    {
        var result = await Validator().ValidateAsync(Valid() with { Year = 2101 });

        Assert.Equal("The year field must not be greater than 2100.", Assert.Single(result.Errors).ErrorMessage);
    }

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static PreviewAccrualQuery Valid() => new()
    {
        TotalAmount = 1200m,
        CompetenceStartDate = new DateOnly(2026, 11, 1),
        CompetenceEndDate = new DateOnly(2027, 2, 28),
    };

    private PreviewAccrualQueryValidator Validator() => new(_harness.Ledger.FiscalYears);
}
