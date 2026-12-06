// <copyright file="UpdatePayrollLedgerSettingsCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Payroll;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UpdatePayrollLedgerSettingsCommandValidatorTests
{
    private readonly LedgerHarness _harness = new();

    private UpdatePayrollLedgerSettingsCommandValidator Validator => new(_harness.Accounts);

    [Fact]
    public async Task AcceptsAnEmptyCommand()
    {
        var result = await Validator.ValidateAsync(new UpdatePayrollLedgerSettingsCommand());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task AcceptsKnownAccountsAndNullsToClear()
    {
        var account = _harness.AddAccount("6000");
        var command = new UpdatePayrollLedgerSettingsCommand
        {
            Accounts = new Dictionary<string, Guid?>(StringComparer.Ordinal)
            {
                [PayrollAccountFields.SalaryExpense] = account.Id,
                [PayrollAccountFields.Rounding] = null,
            },
            WageTypeAccounts = new Optional<IReadOnlyDictionary<string, Guid?>?>(new Dictionary<string, Guid?>(StringComparer.Ordinal) { ["TFR"] = account.Id }),
        };

        var result = await Validator.ValidateAsync(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task RejectsAnUnknownAccount()
    {
        var command = new UpdatePayrollLedgerSettingsCommand
        {
            Accounts = new Dictionary<string, Guid?>(StringComparer.Ordinal) { [PayrollAccountFields.TaxPayable] = Guid.NewGuid() },
        };

        var result = await Validator.ValidateAsync(command);

        var error = Assert.Single(result.Errors);
        Assert.Equal((PayrollAccountFields.TaxPayable, "The selected tax payable account id is invalid."), (error.PropertyName, error.ErrorMessage));
    }

    [Fact]
    public async Task RejectsAnUnknownOrNullWageTypeAccount()
    {
        var command = new UpdatePayrollLedgerSettingsCommand
        {
            WageTypeAccounts = new Optional<IReadOnlyDictionary<string, Guid?>?>(new Dictionary<string, Guid?>(StringComparer.Ordinal)
            {
                ["TFR"] = Guid.NewGuid(),
                ["ADVANCE"] = null,
            }),
        };

        var result = await Validator.ValidateAsync(command);

        Assert.Equal(["wage_type_accounts.ADVANCE", "wage_type_accounts.TFR"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The selected wage type accounts.TFR is invalid.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The wage type accounts.ADVANCE field must be a valid UUID.", StringComparison.Ordinal));
    }
}
