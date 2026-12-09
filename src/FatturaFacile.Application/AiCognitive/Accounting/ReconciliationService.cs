// <copyright file="ReconciliationService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AiCognitive.Accounting;

/// <summary>
/// Proposes matches between the unmatched bank movements and the open invoices (Laravel "AccountingCopilotService::suggestReconciliation"):
/// exact, partial and grouped payments, by amount, payment reference, name similarity and semantic similarity. Every match enters the
/// review queue (and is linked at once when the company policy allows it); nothing is posted to the ledger.
/// </summary>
/// <param name="lines">The bank statement lines.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="queryExecutor">The query executor.</param>
/// <param name="suggestions">The review queue.</param>
public sealed class ReconciliationService(
    IRepository<BankStatementLine> lines,
    IRepository<Invoice> invoices,
    IRepository<Contact> contacts,
    IQueryExecutor queryExecutor,
    SuggestionService suggestions)
{
    /// <summary>The number of movements examined when the caller gives no limit.</summary>
    public const int DefaultLimit = 200;

    /// <summary>The most open invoices a run compares the movements with.</summary>
    public const int MaxInvoices = 5000;

    private const string SourceType = "bank_transaction";

    /// <summary>Proposes the matches of the newest unmatched incoming movements.</summary>
    /// <param name="userId">The user who asked.</param>
    /// <param name="limit">The most movements to examine.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suggestions it created or found, one per movement with a match.</returns>
    public async Task<IReadOnlyList<CognitiveSuggestion>> SuggestAsync(Guid? userId, int limit, CancellationToken cancellationToken)
    {
        var payments = await LoadPaymentsAsync(limit, cancellationToken).ConfigureAwait(false);
        if (payments.Count == 0)
        {
            return [];
        }

        var open = await LoadInvoicesAsync(cancellationToken).ConfigureAwait(false);
        var created = new List<CognitiveSuggestion>();
        foreach (var payment in payments)
        {
            if (ReconciliationMatcher.Best(payment, open) is { } match)
            {
                created.Add(await suggestions.ProposeAsync(Proposal(payment, match, userId), cancellationToken).ConfigureAwait(false));
            }
        }

        return created;
    }

    private static SuggestionProposal Proposal(IncomingPayment payment, ReconciliationMatch match, Guid? userId)
    {
        var invoiceIds = AiJson.Strings(match.InvoiceIds.Select(id => id.ToString("D")));
#pragma warning disable IDE0028 // JsonObject and JsonArray are not collection expression targets.
        var payload = new JsonObject
        {
            ["bank_transaction_id"] = payment.Id.ToString("D"),
            ["invoice_id"] = match.InvoiceId.ToString("D"),
            ["invoice_ids"] = invoiceIds,
            ["match_type"] = match.Type,
            ["amount"] = payment.Amount,
            ["open_amount"] = match.Open,
        };
        var signals = new JsonObject();
        foreach (var signal in match.Signals)
        {
            signals[signal.Key] = signal.Value;
        }

        var citations = new JsonArray();
        foreach (var id in match.InvoiceIds)
        {
            citations.Add(new JsonObject { ["type"] = "invoice", ["reference"] = id.ToString("D") });
        }
#pragma warning restore IDE0028

        return new SuggestionProposal(
            SuggestionKinds.ReconciliationMatch,
            SourceType,
            payload,
            match.Score,
            payment.Id.ToString("D") + ":" + match.InvoiceId.ToString("D"),
            payment.Description,
            signals,
            payment.Amount,
            match.Reasoning,
            citations,
            match.Score >= ReconciliationMatcher.AutoThreshold ? SuggestionPriorities.Normal : SuggestionPriorities.Low,
            Provider: null,
            Model: null,
            userId);
    }

    private async Task<IReadOnlyList<IncomingPayment>> LoadPaymentsAsync(int limit, CancellationToken cancellationToken)
    {
        var rows = await queryExecutor
            .ToListAsync(
                lines.Query()
                    .Where(l => !l.Reconciled && l.Direction == BankingVocabulary.Credit && l.Amount > 0m)
                    .OrderByDescending(l => l.BookingDate)
                    .ThenBy(l => l.Id)
                    .Take(limit),
                cancellationToken)
            .ConfigureAwait(false);
        return [.. rows.Select(l => new IncomingPayment(l.Id, l.Amount, l.Currency, l.BookingDate, l.Description ?? string.Empty, l.Reference))];
    }

    private async Task<IReadOnlyList<OpenInvoice>> LoadInvoicesAsync(CancellationToken cancellationToken)
    {
        string[] unsettled = [InvoiceStatuses.Unpaid, InvoiceStatuses.PartiallyPaid, "partial", "overdue"];
        var rows = await queryExecutor
            .ToListAsync(
                invoices.Query()
                    .Where(i => unsettled.Contains(i.PaymentStatus))
                    .OrderBy(i => i.Date)
                    .ThenBy(i => i.Id)
                    .Take(MaxInvoices)
                    .Join(contacts.Query(), i => i.ContactId, c => c.Id, (i, c) => new { Invoice = i, c.CompanyName, c.LastName }),
                cancellationToken)
            .ConfigureAwait(false);
        return
        [
            .. rows.Select(r => new OpenInvoice(
                r.Invoice.Id,
                r.Invoice.InvoiceNumber,
                r.Invoice.ContactId,
                r.Invoice.Date,
                r.Invoice.Currency,
                Math.Round(r.Invoice.TotalGross - r.Invoice.TotalPaid, 2, MidpointRounding.AwayFromZero),
                r.CompanyName ?? r.LastName ?? string.Empty)),
        ];
    }
}
