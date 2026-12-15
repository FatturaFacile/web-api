// <copyright file="BankLineMatcherTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Banking.Statements;

public sealed class BankLineMatcherTests
{
    private readonly BankingHarness _harness = new();

    [Fact]
    public async Task Find_MatchesACreditToTheOpenInvoiceNamedInTheText()
    {
        var invoice = _harness.AddInvoice("INV-1");
        var line = _harness.AddLine(_harness.AddStatement(), description: "Payment for inv-1 thanks");

        var match = await _harness.Matcher.FindAsync(line, CancellationToken.None);

        Assert.True(match.IsMatch);
        Assert.Equal((BankingVocabulary.InvoiceMatch, invoice.Id), (match.DocumentType, match.DocumentId));
    }

    [Fact]
    public async Task Find_ReadsTheStructuredAndThePaymentReferenceToo()
    {
        _ = _harness.AddInvoice("INV-1");
        var statement = _harness.AddStatement();
        var byReference = _harness.AddLine(statement, reference: "INV-1");

        Assert.True((await _harness.Matcher.FindAsync(byReference, CancellationToken.None)).IsMatch);
    }

    [Fact]
    public async Task Find_IsUnmatchedWithoutAnyTextOrCandidate()
    {
        _ = _harness.AddInvoice("INV-1");
        var statement = _harness.AddStatement();
        var empty = _harness.AddLine(statement);
        var unknown = _harness.AddLine(statement, description: "something else");

        Assert.Equal(BankingVocabulary.Unmatched, (await _harness.Matcher.FindAsync(empty, CancellationToken.None)).ExceptionCode);
        Assert.Equal(BankingVocabulary.Unmatched, (await _harness.Matcher.FindAsync(unknown, CancellationToken.None)).ExceptionCode);
    }

    [Fact]
    public async Task Find_IgnoresPaidProformaAndCreditNoteInvoices()
    {
        var paid = _harness.AddInvoice("INV-1");
        paid.ApplyCollected(60m);
        _ = _harness.AddInvoice("INV-1", type: InvoiceTypes.Proforma);
        _ = _harness.AddInvoice("INV-1", type: InvoiceTypes.CreditNote);
        var line = _harness.AddLine(_harness.AddStatement(), description: "INV-1");

        Assert.Equal(BankingVocabulary.Unmatched, (await _harness.Matcher.FindAsync(line, CancellationToken.None)).ExceptionCode);
    }

    [Fact]
    public async Task Find_ReportsSeveralCandidatesACurrencyMismatchAndAnExcessAmount()
    {
        var statement = _harness.AddStatement();
        var first = _harness.AddInvoice("INV-1");
        _ = _harness.AddInvoice("INV-1 bis");
        var several = await _harness.Matcher.FindAsync(_harness.AddLine(statement, description: "INV-1 bis"), CancellationToken.None);

        _harness.Invoices.Items.Clear();
        var chf = _harness.AddInvoice("INV-2", currency: "CHF");
        var currency = await _harness.Matcher.FindAsync(_harness.AddLine(statement, description: "INV-2"), CancellationToken.None);

        _harness.Invoices.Items.Clear();
        var small = _harness.AddInvoice("INV-3", gross: 10m);
        var excess = await _harness.Matcher.FindAsync(_harness.AddLine(statement, amount: 60m, description: "INV-3"), CancellationToken.None);

        Assert.Equal((BankingVocabulary.MultipleCandidates, first.Id), (several.ExceptionCode, several.DocumentId));
        Assert.Equal((BankingVocabulary.CurrencyMismatch, chf.Id), (currency.ExceptionCode, currency.DocumentId));
        Assert.Equal((BankingVocabulary.AmountMismatch, small.Id), (excess.ExceptionCode, excess.DocumentId));
    }

    [Fact]
    public async Task Find_AllowsAPartialPaymentOfAnInvoice()
    {
        var invoice = _harness.AddInvoice("INV-1", gross: 100m);
        var line = _harness.AddLine(_harness.AddStatement(), amount: 40m, description: "INV-1");

        var match = await _harness.Matcher.FindAsync(line, CancellationToken.None);

        Assert.Equal(invoice.Id, match.DocumentId);
        Assert.True(match.IsMatch);
    }

    [Fact]
    public async Task Find_MatchesADebitToAnOpenSupplierInvoice()
    {
        var passive = _harness.AddPassive("F-77", 122m);
        var line = _harness.AddLine(_harness.AddStatement(), BankingVocabulary.Debit, 122m, "Bonifico F-77");

        var match = await _harness.Matcher.FindAsync(line, CancellationToken.None);

        Assert.Equal((BankingVocabulary.PassiveInvoiceMatch, passive.Id), (match.DocumentType, match.DocumentId));
    }

    [Fact]
    public async Task Find_SkipsCreditNotesAndBlockedSupplierInvoices()
    {
        _ = _harness.AddPassive("F-77", documentType: PassiveInvoiceStatuses.CreditNoteDocumentType);
        var blocked = _harness.AddPassive("F-77");
        blocked.BlockForMatch("price_mismatch");
        var line = _harness.AddLine(_harness.AddStatement(), BankingVocabulary.Debit, 10m, "F-77");

        Assert.Equal(BankingVocabulary.Unmatched, (await _harness.Matcher.FindAsync(line, CancellationToken.None)).ExceptionCode);
    }

    [Fact]
    public async Task Find_RejectsANullLine() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Matcher.FindAsync(null!, CancellationToken.None));
}
