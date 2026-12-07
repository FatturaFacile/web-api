// <copyright file="BankLineReconcilerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Banking.Statements;

public sealed class BankLineReconcilerTests
{
    private readonly BankingHarness _harness = new();

    [Fact]
    public async Task ReconcileStatement_PaysTheMatchedInvoicesAndFilesTheRuleLines()
    {
        var bank = _harness.AddBank();
        var statement = _harness.AddStatement(bank.Id);
        var invoice = _harness.AddInvoice("INV-1");
        var passive = _harness.AddPassive("F-77", 122m);
        var credit = _harness.AddLine(statement, description: "INV-1");
        var debit = _harness.AddLine(statement, BankingVocabulary.Debit, 122m, "F-77");
        var fee = _harness.AddLine(statement, BankingVocabulary.Debit, 5m, "Monthly fee");
        var open = _harness.AddLine(statement, BankingVocabulary.Debit, 7m, "Unknown");
        _ = _harness.AddRule(new BankRuleDefinition { Name = "Fees", Category = BankingVocabulary.BankFee, LedgerAccountCode = "6570", DescriptionContains = "fee" });

        var reconciled = await _harness.Reconciler.ReconcileStatementAsync(statement.Id, CancellationToken.None);

        Assert.Equal(3, reconciled);
        Assert.Equal((BankingVocabulary.InvoiceMatch, invoice.Id), (credit.ReconciliationType, credit.MatchedDocumentId));
        Assert.Equal((BankingVocabulary.PassiveInvoiceMatch, passive.Id), (debit.ReconciliationType, debit.MatchedDocumentId));
        Assert.Equal((BankingVocabulary.RuleMatch, true), (fee.ReconciliationType, fee.JournalEntryId is not null));
        Assert.Equal((false, BankingVocabulary.Unmatched), (open.Reconciled, open.ExceptionCode));
        Assert.Equal(BankingVocabulary.PartiallyReconciled, statement.Status);
        Assert.Equal(_harness.Bank.Id, _harness.InvoicePayments.Items[0].BankAccountId);
    }

    [Fact]
    public async Task ReconcileStatement_RecordsTheExceptionOfALineThatCannotBeMatched()
    {
        _ = _harness.AddBank();
        var statement = _harness.AddStatement();
        _ = _harness.AddInvoice("INV-1", gross: 10m);
        var line = _harness.AddLine(statement, amount: 60m, description: "INV-1");

        var reconciled = await _harness.Reconciler.ReconcileStatementAsync(statement.Id, CancellationToken.None);

        Assert.Equal(0, reconciled);
        Assert.Equal(BankingVocabulary.AmountMismatch, line.ExceptionCode);
        Assert.Equal(BankingVocabulary.Draft, statement.Status);
    }

    [Fact]
    public async Task ReconcileStatement_AppliesTheInactiveAndPriorityOrderOfTheRules()
    {
        var statement = _harness.AddStatement();
        var line = _harness.AddLine(statement, BankingVocabulary.Debit, 5m, "Monthly fee");
        _ = _harness.AddRule(new BankRuleDefinition { Name = "Off", Category = "tax", IsActive = false });
        _ = _harness.AddRule(new BankRuleDefinition { Name = "B", Category = "other", Priority = 20 });
        var winner = _harness.AddRule(new BankRuleDefinition { Name = "A", Category = "interest", Priority = 5 });

        _ = await _harness.Reconciler.ReconcileStatementAsync(statement.Id, CancellationToken.None);

        Assert.Equal((winner.Id, "interest"), (line.ReconciliationRuleId, line.ReconciliationCategory));
        Assert.Null(line.JournalEntryId);
    }

    [Fact]
    public async Task ReconcileStatement_DoesNotApplyARuleToALineWithACandidateInvoice()
    {
        var statement = _harness.AddStatement();
        _ = _harness.AddInvoice("INV-1", currency: "CHF");
        var line = _harness.AddLine(statement, description: "INV-1");
        _ = _harness.AddRule();

        _ = await _harness.Reconciler.ReconcileStatementAsync(statement.Id, CancellationToken.None);

        Assert.Equal(BankingVocabulary.CurrencyMismatch, line.ExceptionCode);
        Assert.False(line.Reconciled);
    }

    [Fact]
    public async Task ReconcileStatement_RefusesAnUnknownStatement() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Reconciler.ReconcileStatementAsync(Guid.NewGuid(), CancellationToken.None));

    [Fact]
    public async Task Match_PaysACustomerInvoiceWithTheChosenHandling()
    {
        _ = _harness.AddBank();
        var statement = _harness.AddStatement();
        var invoice = _harness.AddInvoice(gross: 100m);
        var line = _harness.AddLine(statement, amount: 90m);

        var matched = await _harness.Reconciler.MatchAsync(line.Id, invoice.Id, BankingVocabulary.DifferenceWriteOff, CancellationToken.None);

        Assert.Same(line, matched);
        Assert.Equal((true, 90m, BankingVocabulary.InvoiceMatch), (line.Reconciled, line.ReconciledAmount, line.ReconciliationType));
        Assert.Equal(InvoiceStatuses.Paid, invoice.PaymentStatus);
        Assert.Equal(BankingVocabulary.Reconciled, statement.Status);
    }

    [Fact]
    public async Task Match_PaysASupplierInvoiceWithADebit()
    {
        var statement = _harness.AddStatement();
        var passive = _harness.AddPassive(total: 50m);
        var line = _harness.AddLine(statement, BankingVocabulary.Debit, 50m);

        _ = await _harness.Reconciler.MatchAsync(line.Id, passive.Id, BankingVocabulary.DifferenceNone, CancellationToken.None);

        Assert.Equal((BankingVocabulary.PassiveInvoiceMatch, passive.Id), (line.ReconciliationType, line.MatchedDocumentId));
    }

    [Fact]
    public async Task Match_RefusesTheWrongDirectionAnUnknownDocumentAndAReconciledLine()
    {
        var statement = _harness.AddStatement();
        var invoice = _harness.AddInvoice();
        var passive = _harness.AddPassive();
        var credit = _harness.AddLine(statement);
        var debit = _harness.AddLine(statement, BankingVocabulary.Debit);

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Reconciler.MatchAsync(debit.Id, invoice.Id, "none", CancellationToken.None));
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Reconciler.MatchAsync(credit.Id, passive.Id, "none", CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Reconciler.MatchAsync(credit.Id, Guid.NewGuid(), "none", CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Reconciler.MatchAsync(Guid.NewGuid(), invoice.Id, "none", CancellationToken.None));

        credit.Categorize("tax", null, null, ruleId: null);
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Reconciler.MatchAsync(credit.Id, invoice.Id, "none", CancellationToken.None));
    }

    [Fact]
    public async Task Match_RefusesALineWhoseStatementIsGone()
    {
        var statement = _harness.AddStatement();
        var line = _harness.AddLine(statement);
        _harness.Statements.Items.Clear();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Reconciler.MatchAsync(line.Id, Guid.NewGuid(), "none", CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Reconciler.CategorizeAsync(line.Id, "tax", null, null, CancellationToken.None));
    }

    [Fact]
    public async Task Categorize_FilesTheLineAndPostsTheEntry()
    {
        _ = _harness.AddBank();
        var statement = _harness.AddStatement();
        var line = _harness.AddLine(statement, BankingVocabulary.Debit, 12m);

        var categorized = await _harness.Reconciler.CategorizeAsync(line.Id, BankingVocabulary.BankFee, "6570", "note", CancellationToken.None);

        Assert.Equal((true, BankingVocabulary.CategoryMatch, "note"), (categorized.Reconciled, categorized.ReconciliationType, categorized.ReconciliationNotes));
        Assert.NotNull(categorized.JournalEntryId);
        Assert.Equal(BankingVocabulary.Reconciled, statement.Status);
    }

    [Fact]
    public async Task Categorize_RefusesAReconciledLine()
    {
        var line = _harness.AddLine(_harness.AddStatement());
        line.Categorize("tax", null, null, ruleId: null);

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Reconciler.CategorizeAsync(line.Id, "other", null, null, CancellationToken.None));
    }

    [Fact]
    public async Task Unmatch_UndoesAnInvoiceMatch()
    {
        _ = _harness.AddBank();
        var statement = _harness.AddStatement();
        var invoice = _harness.AddInvoice();
        var line = _harness.AddLine(statement);
        _ = await _harness.Reconciler.MatchAsync(line.Id, invoice.Id, "none", CancellationToken.None);

        var undone = await _harness.Reconciler.UnmatchAsync(line.Id, CancellationToken.None);

        Assert.False(undone.Reconciled);
        Assert.Empty(_harness.InvoicePayments.Items);
        Assert.Equal(0m, invoice.TotalPaid);
        Assert.Equal(BankingVocabulary.Draft, statement.Status);
    }

    [Fact]
    public async Task Unmatch_ReversesACategoryEntry()
    {
        _ = _harness.AddBank();
        var line = _harness.AddLine(_harness.AddStatement(), BankingVocabulary.Debit, 12m);
        _ = await _harness.Reconciler.CategorizeAsync(line.Id, BankingVocabulary.BankFee, "6570", null, CancellationToken.None);

        _ = await _harness.Reconciler.UnmatchAsync(line.Id, CancellationToken.None);

        Assert.Equal(0m, _harness.Posting.NetDebit(_harness.Fees));
        Assert.Null(line.JournalEntryId);
    }

    [Fact]
    public async Task Unmatch_LeavesAnOpenLineAloneAndRefusesAnUnknownOne()
    {
        var line = _harness.AddLine(_harness.AddStatement());

        Assert.Same(line, await _harness.Reconciler.UnmatchAsync(line.Id, CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Reconciler.UnmatchAsync(Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task Unmatch_WorksWhenTheStatementIsGone()
    {
        var line = _harness.AddLine(_harness.AddStatement());
        line.Categorize("tax", null, null, ruleId: null);
        _harness.Statements.Items.Clear();

        var undone = await _harness.Reconciler.UnmatchAsync(line.Id, CancellationToken.None);

        Assert.False(undone.Reconciled);
    }

    [Fact]
    public async Task RefreshStatement_CountsTheReconciledLinesAndChecksItsArgument()
    {
        var statement = _harness.AddStatement();
        var line = _harness.AddLine(statement);
        _ = _harness.AddLine(statement);
        line.Categorize("tax", null, null, ruleId: null);

        await _harness.Reconciler.RefreshStatementAsync(statement, CancellationToken.None);

        Assert.Equal(BankingVocabulary.PartiallyReconciled, statement.Status);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Reconciler.RefreshStatementAsync(null!, CancellationToken.None));
    }
}
