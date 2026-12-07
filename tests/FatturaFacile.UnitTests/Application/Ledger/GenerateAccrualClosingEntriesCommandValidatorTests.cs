// <copyright file="GenerateAccrualClosingEntriesCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GenerateAccrualClosingEntriesCommandValidatorTests
{
    private readonly AccrualHarness _harness = new();

    [Fact]
    public async Task Validate_AcceptsAnEmptyCommand() =>
        Assert.Empty(Properties(await Validator().ValidateAsync(new GenerateAccrualClosingEntriesCommand())));

    [Fact]
    public async Task Validate_AcceptsAFullCommand()
    {
        var command = new GenerateAccrualClosingEntriesCommand
        {
            FiscalYearId = _harness.Journals.Year.Id,
            Year = 2026,
            ItemKeys = [new AccrualItemKey(AccrualSourceTypes.SalesInvoiceLine, Guid.NewGuid())],
            BalanceSheetAccounts = new Dictionary<string, Guid?>(StringComparer.Ordinal) { [AccrualTypes.PrepaidExpense] = _harness.Prepaid.Id, [AccrualTypes.DeferredRevenue] = null },
            AutoGenerateReversals = true,
        };

        Assert.Empty(Properties(await Validator().ValidateAsync(command)));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownFiscalYearAndAYearOutOfRange()
    {
        Assert.Equal(["fiscal_year_id"], Properties(await Validator().ValidateAsync(new GenerateAccrualClosingEntriesCommand { FiscalYearId = Guid.NewGuid() })));
        Assert.Equal(["year"], Properties(await Validator().ValidateAsync(new GenerateAccrualClosingEntriesCommand { Year = 1899 })));
        Assert.Equal(["year"], Properties(await Validator().ValidateAsync(new GenerateAccrualClosingEntriesCommand { Year = 2101 })));
    }

    [Fact]
    public async Task Validate_ChecksTheKeysOfTheSelectedItems()
    {
        var command = new GenerateAccrualClosingEntriesCommand
        {
            ItemKeys = [new AccrualItemKey(null, null), new AccrualItemKey("other", Guid.NewGuid()), new AccrualItemKey(AccrualSourceTypes.Manual, null)],
        };

        var result = await Validator().ValidateAsync(command);

        Assert.Equal(["item_keys.0.source_line_id", "item_keys.0.source_type", "item_keys.1.source_type", "item_keys.2.source_line_id"], Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The selected item_keys.1.source_type is invalid.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_ChecksTheBalanceSheetAccountsByType()
    {
        var command = new GenerateAccrualClosingEntriesCommand
        {
            BalanceSheetAccounts = new Dictionary<string, Guid?>(StringComparer.Ordinal) { ["other"] = null, [AccrualTypes.PrepaidExpense] = Guid.NewGuid() },
        };

        Assert.Equal(["balance_sheet_accounts", "balance_sheet_accounts.prepaid_expense"], Properties(await Validator().ValidateAsync(command)));
    }

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private GenerateAccrualClosingEntriesCommandValidator Validator() => new(_harness.Ledger.FiscalYears, _harness.Ledger.Accounts);
}
