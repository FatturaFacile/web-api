// <copyright file="TreasuryHelpersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.BankAccounts;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Application.Treasury.Iban;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Treasury;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Treasury;

public sealed class TreasuryHelpersTests
{
    [Theory]
    [InlineData("IT60X0542811101000000123456", true, "IT", null)]
    [InlineData("it60 x054-2811-1010-0000-0123-456", true, "IT", null)]
    [InlineData("CH9300762011623852957", true, "CH", null)]
    [InlineData("12AB", false, null, "invalid_format")]
    [InlineData("", false, null, "invalid_format")]
    [InlineData("ZZ60X0542811101000000123456", false, null, "unknown_country")]
    [InlineData("IT60X05428111010000001234567", false, "IT", "invalid_length")]
    [InlineData("IT61X0542811101000000123456", false, "IT", "invalid_checksum")]
    public void IbanDiagnosis_SaysWhyAnIbanFails(string iban, bool valid, string? country, string? reason)
    {
        var verdict = IbanDiagnosis.Check(iban);

        Assert.Equal((valid, country, reason), (verdict.IsValid, verdict.Country, verdict.Reason));
        Assert.Equal(valid, IbanDiagnosis.IsValid(iban));
    }

    [Fact]
    public void IbanDiagnosis_NormalizesNullAndNoise()
    {
        Assert.Equal(string.Empty, IbanDiagnosis.Normalize(null));
        Assert.Equal("AB12", IbanDiagnosis.Normalize(" ab-12 "));
        Assert.False(IbanDiagnosis.IsValid(null));
    }

    [Fact]
    public void BankAccountPatterns_AcceptTheSwissIdentifiers()
    {
        Assert.True(BankAccountPatterns.IsBic("UBSWCHZH80A"));
        Assert.True(BankAccountPatterns.IsBic("UBSWCHZH"));
        Assert.False(BankAccountPatterns.IsBic("UBS"));
        Assert.True(BankAccountPatterns.IsQrIban("CH4431999123000889012"));
        Assert.False(BankAccountPatterns.IsQrIban("CH9300762011623852957"));
        Assert.True(BankAccountPatterns.IsQrIid("30000"));
        Assert.False(BankAccountPatterns.IsQrIid("32000"));
        Assert.True(BankAccountPatterns.IsBesrId("123456"));
        Assert.False(BankAccountPatterns.IsBesrId("12345"));
        Assert.True(BankAccountPatterns.IsCurrency("CHF"));
        Assert.False(BankAccountPatterns.IsCurrency("CH1"));
        Assert.False(BankAccountPatterns.IsBic(null!));
    }

    [Fact]
    public void TreasuryRules_TwoDecimalsAndMovementAmount_ReportTheOffendingField()
    {
        List<ValidationFailure> failures = [];

        TreasuryRules.TwoDecimals(failures, "amount", new Optional<decimal?>(1.234m));
        TreasuryRules.TwoDecimals(failures, "amount", new Optional<decimal?>(1.23m));
        TreasuryRules.MovementAmount(failures, "other", new Optional<decimal?>(0m));
        TreasuryRules.MovementAmount(failures, "fine", new Optional<decimal?>(5m));

        Assert.Equal(["amount", "other"], failures.Select(f => f.PropertyName));
    }

    [Fact]
    public void TreasuryLedgerAccounts_NamesThePreferenceOfEachChargeAndRequiresTheLedgerLink()
    {
        Assert.Equal("bank_charges_account_code", TreasuryLedgerAccounts.SettingOf(TreasuryMovementTypes.BankFee));
        Assert.Equal("interest_income_account_code", TreasuryLedgerAccounts.SettingOf(TreasuryMovementTypes.InterestIncome));
        Assert.Equal("interest_expense_account_code", TreasuryLedgerAccounts.SettingOf(TreasuryMovementTypes.InterestExpense));
        var unlinked = new BankAccount("Bank", "CH9300762011623852957");
        var ledger = Guid.NewGuid();
        var linked = new BankAccount("Bank", "CH9300762011623852957");
        linked.Configure("CHF", ledger, isDefault: false, isActive: true);

        var error = Assert.Throws<FieldRuleViolationException>(() => TreasuryLedgerAccounts.BankOf(unlinked, "bank_account_id"));

        Assert.Equal(ledger, TreasuryLedgerAccounts.BankOf(linked, "bank_account_id"));
        Assert.Equal((TreasuryErrors.BankAccountNotLinkedCode, "bank_account_id"), (error.Code, error.Field));
        _ = Assert.Throws<ArgumentNullException>(() => TreasuryLedgerAccounts.BankOf(null!, "x"));
    }

    [Fact]
    public void TreasuryErrors_CarryTheirCodes()
    {
        Assert.Equal(TreasuryErrors.BankAccountNotFoundCode, TreasuryErrors.BankAccountNotFound().Code);
        Assert.Equal(TreasuryErrors.TransferSameAccountCode, TreasuryErrors.TransferSameAccount().Code);
        Assert.Equal(TreasuryErrors.TransferCurrencyCode, TreasuryErrors.TransferCurrency().Code);
        Assert.Equal(TreasuryErrors.TransferAccountsInactiveCode, TreasuryErrors.TransferAccountsInactive().Code);
        Assert.Equal(TreasuryErrors.BankAccountInactiveCode, TreasuryErrors.BankAccountInactive().Code);
        Assert.Equal(TreasuryErrors.ChargeAccountNotConfiguredCode, TreasuryErrors.ChargeAccountNotConfigured("x").Code);
        Assert.Equal(TreasuryErrors.LedgerAccountUnknownCode, TreasuryErrors.LedgerAccountUnknown("6999").Code);
        Assert.Equal(TreasuryErrors.BalancePeriodCode, TreasuryErrors.BalancePeriodTooLong().Code);
    }

    [Fact]
    public void TreasuryPresenter_ShowsTheAccountAndTheMovement()
    {
        var account = new BankAccount("Bank", "CH9300762011623852957");
        account.OpenWith(10m);
        var movement = new TreasuryBankMovement(TreasuryMovementTypes.BankFee, account.Id, null, 2m, "CHF", new DateOnly(2026, 1, 2), "k");
        movement.Describe("Fee");

        var shownAccount = TreasuryPresenter.Present(account);
        var shownMovement = TreasuryPresenter.Present(movement);

        Assert.Equal(("Bank", "CH9300762011623852957", 10m, false), (shownAccount.BankName, shownAccount.Iban, shownAccount.CurrentBalance, shownAccount.IsPoolHeader));
        Assert.Equal(("bank_fee", 2m, "Fee", "k"), (shownMovement.MovementType, shownMovement.Amount, shownMovement.Description, shownMovement.IdempotencyKey));
        _ = Assert.Throws<ArgumentNullException>(() => TreasuryPresenter.Present((BankAccount)null!));
        _ = Assert.Throws<ArgumentNullException>(() => TreasuryPresenter.Present((TreasuryBankMovement)null!));
    }
}
