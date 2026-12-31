// <copyright file="PaymentLinkCollector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>
/// Books a confirmed payment on the invoice of its link (Laravel "PaymentLinkService::register"). A payment that does not match the
/// link, arrives after a cancellation or that the invoice cannot take is kept in review for a person. Nothing is saved here.
/// </summary>
/// <param name="links">The links.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="payments">The payments of the invoices.</param>
/// <param name="journal">The ledger entry of a receipt.</param>
/// <param name="timeline">The document timeline.</param>
/// <param name="time">The clock.</param>
public sealed class PaymentLinkCollector(
    IRepository<PortalPaymentLink> links,
    IRepository<Invoice> invoices,
    IRepository<InvoicePayment> payments,
    IInvoicePaymentJournalPoster journal,
    IDocumentEventRecorder timeline,
    TimeProvider time)
{
    /// <summary>The FatturaPA code of a card payment.</summary>
    public const string PaymentMethodCode = "MP08";

    /// <summary>Applies a confirmation.</summary>
    /// <param name="provider">The provider.</param>
    /// <param name="confirmation">The confirmation.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task CollectAsync(string provider, PaymentConfirmation confirmation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentNullException.ThrowIfNull(confirmation);
        return CollectCoreAsync(provider, confirmation, cancellationToken);
    }

    private static string Money(decimal amount, string currency) => string.Create(CultureInfo.InvariantCulture, $"{amount:0.00} {currency}");

    private static bool CanTake([NotNullWhen(true)] Invoice? invoice, PortalPaymentLink link) =>
        invoice is { IsProforma: false, IsCreditNote: false }
            && link.Amount <= invoice.OutstandingAmount
            && string.Equals(invoice.Currency, link.Currency, StringComparison.Ordinal);

    private async Task CollectCoreAsync(string provider, PaymentConfirmation confirmation, CancellationToken cancellationToken)
    {
        var reference = confirmation.Reference;
        var found = await links.ListAsync(l => l.Provider == provider && l.ProviderReference == reference, cancellationToken).ConfigureAwait(false);
        // Reads by predicate are untracked; the status is a concurrency token, so the row to change is read tracked.
        var link = found.Count > 0 ? await links.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) : null;
        if (link is null)
        {
            return;
        }

        if (string.Equals(link.Status, PortalPaymentLink.CancelledStatus, StringComparison.Ordinal))
        {
            Review(link, $"Paid {Money(confirmation.Amount, confirmation.Currency)} after the link was cancelled.");
            return;
        }

        if (!string.Equals(link.Status, PortalPaymentLink.OpenStatus, StringComparison.Ordinal))
        {
            return;
        }

        if (confirmation.Amount != link.Amount || !string.Equals(confirmation.Currency, link.Currency, StringComparison.Ordinal))
        {
            Review(link, $"Paid {Money(confirmation.Amount, confirmation.Currency)}, expected {Money(link.Amount, link.Currency)}.");
            return;
        }

        var invoice = await invoices.GetByIdAsync(link.InvoiceId, cancellationToken).ConfigureAwait(false);
        if (!CanTake(invoice, link))
        {
            Review(link, $"Paid {Money(confirmation.Amount, confirmation.Currency)}, which the invoice can no longer take.");
            return;
        }

        var now = time.GetUtcNow().UtcDateTime;
        var payment = new InvoicePayment(invoice.Id, link.Amount, DateOnly.FromDateTime(now));
        payment.AssignTenant(invoice.TenantId);
        payment.SetDetails(PaymentMethodCode, reference.Length <= 100 ? reference : reference[..100], notes: null);
        await payments.AddAsync(payment, cancellationToken).ConfigureAwait(false);
        invoice.ApplyCollected(invoice.TotalPaid + link.Amount);
        invoices.Update(invoice);
        await timeline.RecordAsync(
            DocumentTypes.Invoice,
            invoice.Id,
            "payment_recorded",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["amount"] = link.Amount, ["payment_id"] = payment.Id },
            cancellationToken).ConfigureAwait(false);
        payment.LinkJournalEntry(await journal.PostAsync(invoice, payment, bankAccountId: null, cancellationToken).ConfigureAwait(false));
        link.MarkPaid(payment.Id, now);
        links.Update(link);
    }

    private void Review(PortalPaymentLink link, string reason)
    {
        link.MarkForReview(reason);
        links.Update(link);
    }
}
