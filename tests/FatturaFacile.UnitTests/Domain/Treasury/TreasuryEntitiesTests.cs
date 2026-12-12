// <copyright file="TreasuryEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.UnitTests.Domain.Treasury;

public sealed class TreasuryEntitiesTests
{
    private const string Iban = "CH9300762011623852957";

    [Fact]
    public void BankAccount_StartsAsAnActiveCheckingAccountWithEmptyBalances()
    {
        var account = new BankAccount("Bank", Iban);

        Assert.Equal((BankAccountTypes.Checking, 0m, 0m, 0m, false), (account.AccountType, account.CurrentBalance, account.AvailableBalance, account.OpeningBalance, account.IsPoolHeader));
        Assert.Null(account.BranchName);
        Assert.Null(account.ReconciliationTolerance);
    }

    [Fact]
    public void BankAccount_OpenWith_SetsTheThreeBalances_AndMovementsMoveTheRunningOnes()
    {
        var account = new BankAccount("Bank", Iban);

        account.OpenWith(100m);
        account.ApplyMovement(-30m);
        account.ApplyMovement(5.5m);

        Assert.Equal((100m, 75.5m, 75.5m), (account.OpeningBalance, account.CurrentBalance, account.AvailableBalance));
    }

    [Fact]
    public void BankAccount_Describe_StoresTheDetails_AndAPoolHeaderIsFlagged()
    {
        var account = new BankAccount("Bank", Iban);

        account.Describe(new BankAccountDetails("Branch", "UBSWCHZH80A", "CH4431999123000889012", "31999", "123456", "09", 0.5m, 2m, "ACC-1", BankAccountTypes.CashPoolHeader, 10m, 20m));
        account.Rename(" Renamed ");

        Assert.Equal(("Renamed", "Branch", "UBSWCHZH80A", "CH4431999123000889012", "31999", "123456", "09"), (account.BankName, account.BranchName, account.BicSwift, account.QrIban, account.QrIid, account.BesrId, account.PreferredPainVersion));
        Assert.Equal((0.5m, 2m, "ACC-1", 10m, 20m, true), (account.ReconciliationTolerance, account.ReconciliationMaxFee, account.AccountNumber, account.OverdraftLimit, account.CreditLineLimit, account.IsPoolHeader));
        _ = Assert.Throws<ArgumentNullException>(() => account.Describe(null!));
        _ = Assert.Throws<ArgumentException>(() => account.Rename(" "));
    }

    [Fact]
    public void BankAccountVocabulary_ListsEveryValue()
    {
        Assert.Equal(5, BankAccountTypes.All.Count);
        Assert.Equal(["bank_fee", "interest_income", "interest_expense"], TreasuryMovementTypes.Charges);
        Assert.Equal(4, TreasuryMovementTypes.All.Count);
    }

    [Fact]
    public void BankAccountBalance_KeepsTheSnapshot()
    {
        var accountId = Guid.NewGuid();
        var snapshot = new BankAccountBalance(accountId, new DateOnly(2026, 1, 31), 10.5m, 9m);
        var tenant = Guid.NewGuid();

        snapshot.AssignTenant(tenant);

        Assert.Equal((accountId, new DateOnly(2026, 1, 31), 10.5m, 9m, tenant), (snapshot.BankAccountId, snapshot.BalanceDate, snapshot.LedgerBalance, snapshot.AvailableBalance, snapshot.TenantId));
    }

    [Fact]
    public void TreasuryBankMovement_RecordsTheMovement_CutsTheDescriptionAndLinksTheJournal()
    {
        var account = Guid.NewGuid();
        var counter = Guid.NewGuid();
        var movement = new TreasuryBankMovement(TreasuryMovementTypes.Transfer, account, counter, 12.5m, "eur", new DateOnly(2026, 2, 3), "key-1");
        var journal = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        movement.Describe(new string('d', 300));
        movement.LinkJournal(journal);
        movement.AssignTenant(tenant);

        Assert.Equal(("transfer", account, counter, 12.5m, "EUR", new DateOnly(2026, 2, 3), "key-1"), (movement.MovementType, movement.BankAccountId, movement.CounterBankAccountId, movement.Amount, movement.Currency, movement.MovementDate, movement.IdempotencyKey));
        Assert.Equal((TreasuryBankMovement.DescriptionMaxLength, journal, tenant), (movement.Description.Length, movement.JournalEntryId, movement.TenantId));
        _ = Assert.Throws<ArgumentException>(() => movement.Describe(" "));
        _ = Assert.Throws<ArgumentException>(() => new TreasuryBankMovement(TreasuryMovementTypes.BankFee, account, null, 1m, "EUR", new DateOnly(2026, 2, 3), " "));
    }
}
