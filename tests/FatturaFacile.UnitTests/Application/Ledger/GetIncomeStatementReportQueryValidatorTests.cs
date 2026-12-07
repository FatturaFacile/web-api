// <copyright file="GetIncomeStatementReportQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetIncomeStatementReportQueryValidatorTests
{
    private readonly LedgerHarness _ledger = new();

    [Fact]
    public async Task Validate_AcceptsACompleteQuery() =>
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid())));

    [Fact]
    public async Task Validate_AppliesTheRulesOfTheRangeReports()
    {
        var result = await Validator().ValidateAsync(new GetIncomeStatementReportQuery
        {
            CompareTo = new DateOnly(2025, 12, 31),
            CostCenterId = Guid.NewGuid(),
            ProfitCenterId = Guid.NewGuid(),
            Ledger = "other",
            Columns = 3,
            PresentationCurrency = "X",
        });

        Assert.Equal(["columns", "compare_from", "cost_center_id", "from", "ledger", "presentation_currency", "profit_center_id", "to"], Properties(result));
    }

    [Fact]
    public async Task Validate_AcceptsExistingDimensionsAndTheComparison()
    {
        var (cost, profit) = (new CostCenter("CC", "Cost"), new ProfitCenter("PC", "Profit"));
        _ledger.CostCenters.Items.Add(cost);
        _ledger.ProfitCenters.Items.Add(profit);

        var query = Valid() with { CostCenterId = cost.Id, ProfitCenterId = profit.Id, CompareFrom = new DateOnly(2025, 1, 1), CompareTo = new DateOnly(2025, 12, 31), Ledger = "ifrs", Columns = 2, PresentationCurrency = "USD" };

        Assert.Empty(Properties(await Validator().ValidateAsync(query)));
    }

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static GetIncomeStatementReportQuery Valid() => new() { From = new DateOnly(2026, 1, 1), To = new DateOnly(2026, 12, 31) };

    private GetIncomeStatementReportQueryValidator Validator() => new(_ledger.CostCenters, _ledger.ProfitCenters);
}
