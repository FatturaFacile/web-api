// <copyright file="BankLineCategoryPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Banking.Statements;

public sealed class BankLineCategoryPosterTests
{
    private readonly BankingHarness _harness = new();

    [Fact]
    public async Task Post_ADebitChargesTheLedgerAccountAndCreditsTheBank()
    {
        var line = Categorized(BankingVocabulary.Debit, 12m, "6570");

        var entry = await _harness.Categories.PostAsync(line, _harness.Bank.Id, CancellationToken.None);

        Assert.NotNull(entry);
        Assert.Equal(-12m, _harness.Posting.NetDebit(_harness.Bank));
        Assert.Equal(12m, _harness.Posting.NetDebit(_harness.Fees));
    }

    [Fact]
    public async Task Post_ACreditDebitsTheBank()
    {
        var line = Categorized(BankingVocabulary.Credit, 30m, "6570");

        _ = await _harness.Categories.PostAsync(line, _harness.Bank.Id, CancellationToken.None);

        Assert.Equal(30m, _harness.Posting.NetDebit(_harness.Bank));
    }

    [Fact]
    public async Task Post_IsIdempotentPerLine()
    {
        var line = Categorized(BankingVocabulary.Debit, 12m, "6570");

        var first = await _harness.Categories.PostAsync(line, _harness.Bank.Id, CancellationToken.None);
        var second = await _harness.Categories.PostAsync(line, _harness.Bank.Id, CancellationToken.None);

        Assert.Equal(first, second);
        _ = Assert.Single(_harness.Posting.Journals.Entries.Items);
    }

    [Fact]
    public async Task Post_DoesNothingWithoutABankLedgerAccountOrALedgerAccountCode()
    {
        var withCode = Categorized(BankingVocabulary.Debit, 12m, "6570");
        var withoutCode = Categorized(BankingVocabulary.Debit, 12m, null);

        Assert.Null(await _harness.Categories.PostAsync(withCode, bankLedgerAccountId: null, CancellationToken.None));
        Assert.Null(await _harness.Categories.PostAsync(withoutCode, _harness.Bank.Id, CancellationToken.None));
        Assert.Empty(_harness.Posting.Journals.Entries.Items);
    }

    [Fact]
    public async Task Post_RefusesAnUnknownLedgerAccountCode()
    {
        var line = Categorized(BankingVocabulary.Debit, 12m, "9999");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Categories.PostAsync(line, _harness.Bank.Id, CancellationToken.None));

        Assert.Contains("ledger_account_code", error.Errors.Keys);
    }

    [Fact]
    public async Task Undo_ReversesThePostedEntryAndIgnoresALineWithoutOne()
    {
        var posted = Categorized(BankingVocabulary.Debit, 12m, "6570");
        var plain = Categorized(BankingVocabulary.Debit, 5m, null);
        _ = await _harness.Categories.PostAsync(posted, _harness.Bank.Id, CancellationToken.None);

        await _harness.Categories.UndoAsync(posted, BankingHarness.BookingDate, CancellationToken.None);
        await _harness.Categories.UndoAsync(plain, BankingHarness.BookingDate, CancellationToken.None);

        Assert.Equal(0m, _harness.Posting.NetDebit(_harness.Bank));
        Assert.Equal(2, _harness.Posting.Journals.Entries.Items.Count);
    }

    [Fact]
    public async Task PostAndUndo_CheckTheirArgument()
    {
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Categories.PostAsync(null!, null, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Categories.UndoAsync(null!, BankingHarness.BookingDate, CancellationToken.None));
    }

    private BankStatementLine Categorized(string direction, decimal amount, string? code)
    {
        var line = _harness.AddLine(_harness.AddStatement(), direction, amount);
        line.Categorize(BankingVocabulary.BankFee, code, null, ruleId: null);
        return line;
    }
}
