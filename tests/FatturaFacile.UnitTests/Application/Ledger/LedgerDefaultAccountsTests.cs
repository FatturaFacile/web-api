// <copyright file="LedgerDefaultAccountsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Settings;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

/// <summary>
/// Tests the accounts of the money movements and the reversal of a source document.
/// </summary>
public sealed class LedgerDefaultAccountsTests
{
    private const string MappedIban = "IT60X0542811101000000123456";

    private readonly PostingHarness _harness = new();

    /// <summary>
    /// A configured role wins over the standard account.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task Roles_WinOverTheStandardAccounts()
    {
        var receivables = _harness.AddRole(PostingAccountRoles.Receivables, "1200");
        var payables = _harness.AddRole(PostingAccountRoles.Payables, "2100", LedgerAccountTypes.Liability);
        var discount = _harness.AddRole(PostingAccountRoles.CashDiscountReceived, "4900", LedgerAccountTypes.Revenue);
        var rounding = _harness.AddRole(PostingAccountRoles.Rounding, "7990", LedgerAccountTypes.Expense);

        Assert.Equal(receivables.Id, await _harness.DefaultAccounts.ReceivablesAsync(CancellationToken.None));
        Assert.Equal(payables.Id, await _harness.DefaultAccounts.PayablesAsync(CancellationToken.None));
        Assert.Equal(discount.Id, await _harness.DefaultAccounts.CashDiscountReceivedAsync(CancellationToken.None));
        Assert.Equal(rounding.Id, await _harness.DefaultAccounts.RoundingAsync(CancellationToken.None));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    /// <summary>
    /// A missing standard account is created and saved once.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task StandardAccounts_AreCreatedOnFirstUse()
    {
        var first = await _harness.DefaultAccounts.PayablesAsync(CancellationToken.None);
        var second = await _harness.DefaultAccounts.PayablesAsync(CancellationToken.None);

        Assert.Equal(first, second);
        var account = _harness.Account("2000");
        Assert.Equal((LedgerAccountTypes.Liability, "supplier", true), (account.AccountType, account.ReconciliationType, account.IsReconciliationAccount));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    /// <summary>
    /// The bank is resolved by IBAN, then currency, then default.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task Bank_PrefersTheIbanThenTheCurrencyThenTheDefault()
    {
        var main = Link("CH9300762011623852957", "EUR", "1011", isDefault: true);
        var francs = Link("CH5604835012345678009", "CHF", "1012", isDefault: false);

        Assert.Equal(francs, await _harness.DefaultAccounts.BankAsync("EUR", "CH56 0483 5012 3456 7800 9", CancellationToken.None));
        Assert.Equal(francs, await _harness.DefaultAccounts.BankAsync("CHF", null, CancellationToken.None));
        Assert.Equal(main, await _harness.DefaultAccounts.BankAsync("USD", null, CancellationToken.None));
    }

    /// <summary>
    /// The preference maps an IBAN without a bank account to a ledger code.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task Bank_UsesTheAccountCodeMappedToTheIban()
    {
        var mapping = JsonElement.Parse($$"""{ "{{MappedIban}}": "1033" }""");
        _ = _harness.Ledger.Tenant.UpdatePreferences(TenantPreferenceGroups.Accounting, new Dictionary<string, JsonElement>(StringComparer.Ordinal) { ["bank_accounts"] = mapping });

        var id = await _harness.DefaultAccounts.BankAsync("EUR", MappedIban, CancellationToken.None);

        Assert.Equal(_harness.Account("1033").Id, id);
    }

    /// <summary>
    /// Without a usable bank account the standard one is used.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task Bank_FallsBackToTheStandardAccount()
    {
        var broken = new BankAccount("Broken", "CH9300762011623852957");
        broken.Configure("EUR", Guid.NewGuid(), isDefault: true, isActive: true);
        _harness.BankAccounts.Items.Add(broken);

        var id = await _harness.DefaultAccounts.BankAsync("EUR", MappedIban, CancellationToken.None);

        Assert.Equal(_harness.Account("1020").Id, id);
    }

    /// <summary>
    /// The reversal takes the document date, or today when that date has no open period, and happens once.
    /// </summary>
    /// <param name="documentYear">The year of the document date.</param>
    /// <returns>The task of the test.</returns>
    [Theory]
    [InlineData(2026)]
    [InlineData(2035)]
    public async Task ReverseSource_UsesTheDocumentDateOrTodayAndReversesOnce(int documentYear)
    {
        var source = Guid.NewGuid();
        var booked = new DateOnly(2026, 3, 10);
        var today = new DateOnly(2026, 7, 1);
        _ = await _harness.Poster.PostAsync(
            new SourcePosting(
                JournalTypes.CustomerPaymentSource,
                source,
                booked,
                "Collection",
                [
                    new JournalPostingLine { AccountId = _harness.Journals.Debit.Id, DebitAmount = 5m },
                    new JournalPostingLine { AccountId = _harness.Journals.Credit.Id, CreditAmount = 5m },
                ]),
            CancellationToken.None);
        var documentDate = new DateOnly(documentYear, 3, 10);

        await _harness.Poster.ReverseSourceAsync(JournalTypes.CustomerPaymentSource, source, documentDate, today, "Undone", CancellationToken.None);
        await _harness.Poster.ReverseSourceAsync(JournalTypes.CustomerPaymentSource, source, documentDate, today, "Undone", CancellationToken.None);
        await _harness.Poster.ReverseSourceAsync(JournalTypes.CustomerPaymentSource, Guid.NewGuid(), documentDate, today, "Undone", CancellationToken.None);

        var reversal = Assert.Single(_harness.Journals.Entries.Items, e => string.Equals(e.JournalType, JournalTypes.Reversing, StringComparison.Ordinal));
        Assert.Equal(documentYear == 2026 ? documentDate : today, reversal.PostingDate);
        Assert.Equal(0m, _harness.NetDebit(_harness.Journals.Debit));
    }

    private Guid Link(string iban, string currency, string code, bool isDefault)
    {
        var gl = _harness.Ledger.AddAccount(code);
        var bank = new BankAccount("Bank " + code, iban);
        bank.Configure(currency, gl.Id, isDefault, isActive: true);
        _harness.BankAccounts.Items.Add(bank);
        return gl.Id;
    }
}
