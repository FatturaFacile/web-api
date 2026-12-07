// <copyright file="BankStatementLineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;

namespace FatturaFacile.UnitTests.Domain.Banking;

public sealed class BankStatementLineTests
{
    private static readonly DateOnly Booked = new(2026, 7, 5);
    private static readonly string Key = new('b', BankStatement.HashLength);

    [Fact]
    public void New_StartsOpenWithTheValueDateOfTheBooking()
    {
        var statement = Guid.NewGuid();

        var line = Line(statement);

        Assert.Equal((statement, 1, Booked, Booked, "credit", 60m, "EUR"), (line.BankStatementId, line.LineNumber, line.BookingDate, line.ValueDate, line.Direction, line.Amount, line.Currency));
        Assert.False(line.Reconciled);
        Assert.Equal(60m, line.GrossAmount);
        Assert.Null(line.ExceptionCode);
    }

    [Fact]
    public void New_RejectsAnUnknownDirectionAndANonPositiveAmount()
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new BankStatementLine(Guid.NewGuid(), 1, Booked, "sideways", 1m, "EUR", Key));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new BankStatementLine(Guid.NewGuid(), 1, Booked, "credit", 0m, "EUR", Key));
    }

    [Fact]
    public void SetValueDateAndDetails_StoreTheMovement()
    {
        var line = Line();
        var tenant = Guid.NewGuid();

        line.AssignTenant(tenant);
        line.SetValueDate(Booked.AddDays(2));
        line.SetDetails("E2E", "RF1234", "Payment INV-1", "Acme", "CH93", "ENTRY", 1.5m);

        Assert.Equal((tenant, Booked.AddDays(2)), (line.TenantId, line.ValueDate));
        Assert.Equal(("E2E", "RF1234", "Payment INV-1", "Acme", "CH93", "ENTRY", 1.5m), (line.Reference, line.QrReference, line.Description, line.CounterpartName, line.CounterpartIban, line.EntryReference, line.FeeAmount));
        Assert.Equal(61.5m, line.GrossAmount);
    }

    [Fact]
    public void SetDetails_RejectsNegativeCharges() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Line().SetDetails(null, null, null, null, null, null, -1m));

    [Fact]
    public void MatchDocument_ReconcilesTheLineWithAnInvoice()
    {
        var line = Line();
        var invoice = Guid.NewGuid();
        line.MarkException(BankingVocabulary.AmountMismatch, invoice);

        line.MatchDocument(BankingVocabulary.InvoiceMatch, invoice, 60m, "paid");

        Assert.True(line.Reconciled);
        Assert.Equal((BankingVocabulary.InvoiceMatch, invoice, 60m, "paid"), (line.ReconciliationType, line.MatchedDocumentId, line.ReconciledAmount, line.ReconciliationNotes));
        Assert.Null(line.ExceptionCode);
        Assert.Null(line.ExceptionCandidateId);
    }

    [Fact]
    public void MatchDocument_RejectsAnUnknownTypeAndANegativeAmount()
    {
        var line = Line();

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => line.MatchDocument("category", Guid.NewGuid(), 1m, null));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => line.MatchDocument(BankingVocabulary.InvoiceMatch, Guid.NewGuid(), -1m, null));
    }

    [Fact]
    public void Categorize_FilesTheLineByHandOrByARule()
    {
        var byHand = Line();
        var byRule = Line();
        var rule = Guid.NewGuid();

        byHand.Categorize("bank_fee", "6570", "note", ruleId: null);
        byRule.Categorize("bank_fee", null, null, rule);

        Assert.Equal((true, BankingVocabulary.CategoryMatch, "bank_fee", "6570", "note", 60m), (byHand.Reconciled, byHand.ReconciliationType, byHand.ReconciliationCategory, byHand.LedgerAccountCode, byHand.ReconciliationNotes, byHand.ReconciledAmount));
        Assert.Equal((BankingVocabulary.RuleMatch, rule), (byRule.ReconciliationType, byRule.ReconciliationRuleId));
    }

    [Fact]
    public void Categorize_RequiresACategory() =>
        Assert.Throws<ArgumentException>(() => Line().Categorize(" ", null, null, ruleId: null));

    [Fact]
    public void LinkJournalEntryAndUnmatch_FollowTheReconciliation()
    {
        var line = Line();
        var entry = Guid.NewGuid();
        line.Categorize("tax", "6700", null, ruleId: null);
        line.LinkJournalEntry(entry);

        Assert.Equal(entry, line.JournalEntryId);

        line.Unmatch();

        Assert.False(line.Reconciled);
        Assert.Null(line.JournalEntryId);
        Assert.Null(line.ReconciliationCategory);
        Assert.Equal(0m, line.ReconciledAmount);
    }

    [Fact]
    public void MarkException_RecordsTheCodeAndTheCandidate()
    {
        var line = Line();
        var candidate = Guid.NewGuid();

        line.MarkException(BankingVocabulary.MultipleCandidates, candidate);

        Assert.Equal((BankingVocabulary.MultipleCandidates, candidate), (line.ExceptionCode, line.ExceptionCandidateId));
        _ = Assert.Throws<ArgumentException>(() => line.MarkException(" ", null));
    }

    private static BankStatementLine Line(Guid? statement = null) =>
        new(statement ?? Guid.NewGuid(), 1, Booked, "credit", 60m, "eur", Key);
}
