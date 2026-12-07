// <copyright file="AccrualSummaryFiltersValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AccrualSummaryFiltersValidatorTests
{
    private readonly AccrualHarness _harness = new();

    [Fact]
    public async Task Validate_AcceptsNoFiltersAndEveryValidFilter()
    {
        var all = new GetAccrualSummaryQuery
        {
            FiscalYearId = _harness.Journals.Year.Id,
            Year = 2026,
            AccrualType = AccrualTypes.PrepaidExpense,
            AccountId = _harness.Expense.Id,
            SourceType = AccrualSourceTypes.JournalLine,
            Status = AccrualItemStatuses.Calculated,
            CompetenceFrom = new DateOnly(2026, 1, 1),
            CompetenceTo = new DateOnly(2026, 1, 1),
            Search = new string('x', AccrualSummaryFilters.SearchMaxLength),
        };

        Assert.Empty(Properties(await Validator().ValidateAsync(new GetAccrualSummaryQuery())));
        Assert.Empty(Properties(await Validator().ValidateAsync(all)));
    }

    [Fact]
    public async Task Validate_RejectsUnknownReferencesAndValues()
    {
        var query = new GetAccrualSummaryQuery
        {
            FiscalYearId = Guid.NewGuid(),
            AccrualType = "other",
            AccountId = Guid.NewGuid(),
            SourceType = "other",
            Status = "other",
        };

        Assert.Equal(["account_id", "accrual_type", "fiscal_year_id", "source_type", "status"], Properties(await Validator().ValidateAsync(query)));
    }

    [Fact]
    public async Task Validate_KeepsTheYearInRange()
    {
        Assert.Equal(["year"], Properties(await Validator().ValidateAsync(new GetAccrualSummaryQuery { Year = 1899 })));
        Assert.Equal(["year"], Properties(await Validator().ValidateAsync(new GetAccrualSummaryQuery { Year = 2101 })));
    }

    [Fact]
    public async Task Validate_TheCompetenceWindowMustNotBeInverted()
    {
        var inverted = new GetAccrualSummaryQuery { CompetenceFrom = new DateOnly(2026, 2, 1), CompetenceTo = new DateOnly(2026, 1, 1) };

        Assert.Equal(["competence_to"], Properties(await Validator().ValidateAsync(inverted)));
        Assert.Empty(Properties(await Validator().ValidateAsync(new GetAccrualSummaryQuery { CompetenceFrom = new DateOnly(2026, 2, 1) })));
    }

    [Fact]
    public async Task Validate_LimitsTheSearchText() =>
        Assert.Equal(["search"], Properties(await Validator().ValidateAsync(new GetAccrualSummaryQuery { Search = new string('x', AccrualSummaryFilters.SearchMaxLength + 1) })));

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private GetAccrualSummaryQueryValidator Validator() => new(_harness.Ledger.FiscalYears, _harness.Ledger.Accounts);
}
