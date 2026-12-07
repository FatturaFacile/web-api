// <copyright file="CreateAccrualCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateAccrualCommandValidatorTests
{
    private readonly AccrualHarness _harness = new();

    [Fact]
    public async Task Validate_AcceptsACompleteCommand() =>
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid())));

    [Fact]
    public async Task Validate_AcceptsAnExistingCostCenter()
    {
        var costCenter = new CostCenter("CC-1", "Sales");
        _harness.Ledger.CostCenters.Items.Add(costCenter);

        Assert.Empty(Properties(await Validator().ValidateAsync(Valid() with { CostCenterId = costCenter.Id })));
    }

    [Fact]
    public async Task Validate_RequiresEveryField()
    {
        var result = await Validator().ValidateAsync(new CreateAccrualCommand());

        Assert.Equal(
            ["accrual_type", "balance_sheet_account_id", "coverage_end", "coverage_start", "cutoff_date", "description", "income_statement_account_id", "total_amount"],
            Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The balance sheet account id field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownTypeAndALongDescription()
    {
        var result = await Validator().ValidateAsync(Valid() with { AccrualType = "other", Description = new string('x', 256) });

        Assert.Equal(["accrual_type", "description"], Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The selected accrual type is invalid.", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task Validate_RequiresAPositiveAmount(int amount) =>
        Assert.Equal(["total_amount"], Properties(await Validator().ValidateAsync(Valid() with { TotalAmount = amount })));

    [Fact]
    public async Task Validate_KeepsTheAmountWithinTheMaximum() =>
        Assert.Equal(["total_amount"], Properties(await Validator().ValidateAsync(Valid() with { TotalAmount = CreateAccrualCommandValidator.MaxAmount + 1m })));

    [Fact]
    public async Task Validate_TheCoverageEndMustFollowTheStart()
    {
        var day = new DateOnly(2026, 11, 1);

        Assert.Equal(["coverage_end"], Properties(await Validator().ValidateAsync(Valid() with { CoverageStart = day, CoverageEnd = day })));
        Assert.Equal(["coverage_start"], Properties(await Validator().ValidateAsync(Valid() with { CoverageStart = null })));
    }

    [Fact]
    public async Task Validate_RejectsUnknownAccountsAndCostCenters()
    {
        var result = await Validator().ValidateAsync(Valid() with { IncomeStatementAccountId = Guid.NewGuid(), BalanceSheetAccountId = Guid.NewGuid(), CostCenterId = Guid.NewGuid() });

        Assert.Equal(["balance_sheet_account_id", "cost_center_id", "income_statement_account_id"], Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The selected income statement account id is invalid.", StringComparison.Ordinal));
    }

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private CreateAccrualCommandValidator Validator() => new(_harness.Ledger.Accounts, _harness.Ledger.CostCenters);

    private CreateAccrualCommand Valid() => new()
    {
        AccrualType = AccrualTypes.PrepaidExpense,
        Description = "Insurance",
        TotalAmount = 1200m,
        CoverageStart = new DateOnly(2026, 11, 1),
        CoverageEnd = new DateOnly(2027, 2, 28),
        CutoffDate = new DateOnly(2026, 12, 31),
        IncomeStatementAccountId = _harness.Expense.Id,
        BalanceSheetAccountId = _harness.Prepaid.Id,
    };
}
