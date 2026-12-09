// <copyright file="InvoiceEmission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.DeclarationsOfIntent;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// The emission of a sales document (Laravel "InvoicingService::postLockedInvoice"): the exchange rate is frozen, the ceiling of the
/// declaration of intent is consumed, the payment schedule is fixed and the document becomes posted. A refused emission leaves
/// nothing behind because the caller saves after it. The ledger entry of the document is booked by <see cref="InvoiceJournalPoster"/>;
/// the Italian fiscal engine is not part of it.
/// </summary>
/// <param name="rates">The exchange rate freezer.</param>
/// <param name="declarations">The declaration of intent consumer.</param>
/// <param name="installments">The payment schedule.</param>
/// <param name="journal">The ledger entry of the document.</param>
/// <param name="waitingPayments">The receipts that waited for the document to reach the ledger.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="currentUser">The current user.</param>
public sealed class InvoiceEmission(
    InvoiceExchangeRateFreezer rates,
    DeclarationOfIntentConsumer declarations,
    InvoiceInstallmentScheduler installments,
    IInvoiceJournalPoster journal,
    WaitingInvoicePayments waitingPayments,
    ITenantCalendar calendar,
    ICurrentUserService currentUser)
{
    /// <summary>
    /// Issues an invoice that is a draft or approved; nothing is saved.
    /// </summary>
    /// <param name="invoice">The invoice, with its totals.</param>
    /// <param name="items">The lines of the document, which may not be saved yet.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the invoice is posted.</returns>
    public Task EmitAsync(Invoice invoice, IReadOnlyList<InvoiceItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(items);
        return EmitCoreAsync(invoice, items, cancellationToken);
    }

    /// <summary>
    /// Checks that the exchange rate of a document can be resolved, so a caller that must not leave a half-staged document behind
    /// refuses it before it stages anything.
    /// </summary>
    /// <param name="currency">The currency of the document.</param>
    /// <param name="date">The date of the document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the rate is known.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">No rate can be found.</exception>
    public Task EnsureRateAsync(string currency, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(currency);
        return rates.ResolveAsync(currency, date, cancellationToken);
    }

    private async Task EmitCoreAsync(Invoice invoice, IReadOnlyList<InvoiceItem> items, CancellationToken cancellationToken)
    {
        await rates.FreezeAsync(invoice, cancellationToken).ConfigureAwait(false);
        if (!invoice.IsCreditNote)
        {
            await declarations.ConsumeAsync(invoice, cancellationToken).ConfigureAwait(false);
        }

        await installments.ScheduleAtIssueAsync(invoice, cancellationToken).ConfigureAwait(false);
        invoice.LinkJournalEntry(await journal.PostAsync(invoice, items, cancellationToken).ConfigureAwait(false));
        var now = await calendar.NowAsync(cancellationToken).ConfigureAwait(false);
        invoice.Issue(now, currentUser.UserId);
        await waitingPayments.PostAsync(invoice, cancellationToken).ConfigureAwait(false);
    }
}
