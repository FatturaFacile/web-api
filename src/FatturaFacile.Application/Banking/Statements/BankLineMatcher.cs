// <copyright file="BankLineMatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Finds the invoice a bank statement line pays and classifies the lines that cannot be matched (Laravel
/// "ReconciliationExceptionClassifier"). A credit pays an open customer invoice, a debit an open supplier invoice; the invoice is
/// the one whose number appears in the remittance text or in a reference of the line. No candidate is "unmatched", several are
/// "multiple_candidates", a candidate in another currency is "currency_mismatch" and a line above the open amount of its candidate
/// is "amount_mismatch".
/// </summary>
/// <param name="invoices">The customer invoice repository.</param>
/// <param name="passiveInvoices">The supplier invoice repository.</param>
public sealed class BankLineMatcher(IRepository<Invoice> invoices, IRepository<PassiveInvoice> passiveInvoices)
{
    /// <summary>
    /// Finds the invoice a line pays.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The match or the exception.</returns>
    public Task<BankLineMatch> FindAsync(BankStatementLine line, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        var text = $"{line.Description} {line.QrReference} {line.Reference}".Trim();
        return text.Length == 0
            ? Task.FromResult(BankLineMatch.Exception(BankingVocabulary.Unmatched))
            : FindByDirectionAsync(line, text, cancellationToken);
    }

    private static BankLineMatch Classify<T>(IReadOnlyList<T> candidates, Func<T, Guid> id, Func<T, string> currency, Func<T, decimal> open, BankStatementLine line, string documentType) =>
        candidates.Count switch
        {
            0 => BankLineMatch.Exception(BankingVocabulary.Unmatched),
            1 => ClassifySingle(line, id(candidates[0]), currency(candidates[0]), open(candidates[0]), documentType),
            _ => BankLineMatch.Exception(BankingVocabulary.MultipleCandidates, id(candidates[0])),
        };

    private static BankLineMatch ClassifySingle(BankStatementLine line, Guid id, string currency, decimal open, string documentType) =>
        string.Equals(currency, line.Currency, StringComparison.Ordinal)
            ? ClassifyAmount(line, id, open, documentType)
            : BankLineMatch.Exception(BankingVocabulary.CurrencyMismatch, id);

    private static BankLineMatch ClassifyAmount(BankStatementLine line, Guid id, decimal open, string documentType) =>
        line.Amount > open ? BankLineMatch.Exception(BankingVocabulary.AmountMismatch, id) : BankLineMatch.Matched(documentType, id);

    private Task<BankLineMatch> FindByDirectionAsync(BankStatementLine line, string text, CancellationToken cancellationToken) =>
        string.Equals(line.Direction, BankingVocabulary.Credit, StringComparison.Ordinal)
            ? FindInvoiceAsync(line, text, cancellationToken)
            : FindPassiveInvoiceAsync(line, text, cancellationToken);

    private async Task<BankLineMatch> FindInvoiceAsync(BankStatementLine line, string text, CancellationToken cancellationToken)
    {
        var open = await invoices.ListAsync(
            i => i.PaymentStatus != InvoiceStatuses.Paid && i.InvoiceType != InvoiceTypes.Proforma && i.InvoiceType != InvoiceTypes.CreditNote,
            cancellationToken).ConfigureAwait(false);
        var named = open.Where(i => text.Contains(i.InvoiceNumber, StringComparison.OrdinalIgnoreCase)).OrderBy(static i => i.Date).ToList();
        return Classify(named, static i => i.Id, static i => i.Currency, static i => i.OutstandingAmount, line, BankingVocabulary.InvoiceMatch);
    }

    private async Task<BankLineMatch> FindPassiveInvoiceAsync(BankStatementLine line, string text, CancellationToken cancellationToken)
    {
        var open = await passiveInvoices.ListAsync(i => i.PaymentStatus != PassiveInvoiceStatuses.Paid, cancellationToken).ConfigureAwait(false);
        var named = open
            .Where(i => !i.IsCreditNote && !i.IsPaymentBlocked && text.Contains(i.InvoiceNumber, StringComparison.OrdinalIgnoreCase))
            .OrderBy(static i => i.Date)
            .ToList();
        return Classify(named, static i => i.Id, static i => i.Currency, static i => i.OpenAmount, line, BankingVocabulary.PassiveInvoiceMatch);
    }
}
