// <copyright file="DeferredInvoicer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Issues one deferred invoice for several delivery notes of the same customer that were dispatched and not billed yet (Laravel
/// "OrderBillingService::issueDeferredInvoice"). Each line keeps its delivery note line, so the order lines are billed, and the
/// notes end invoiced. Every refusal is raised before anything is staged, and the exchange rate is resolved up front, so a
/// refused group leaves nothing behind. The TD24 document type of an Italian company is not stored: the Italian fiscal engine
/// belongs to another slice.
/// </summary>
/// <param name="notes">The delivery note repository.</param>
/// <param name="noteItems">The delivery note line repository.</param>
/// <param name="orders">The order repository.</param>
/// <param name="orderItems">The order line repository.</param>
/// <param name="billing">The billing lines.</param>
/// <param name="issuer">The service that numbers and issues a document.</param>
/// <param name="completion">The service that completes the creation of an invoice.</param>
public sealed class DeferredInvoicer(
    IRepository<DeliveryNote> notes,
    IRepository<DeliveryNoteItem> noteItems,
    IRepository<SalesOrder> orders,
    IRepository<SalesOrderItem> orderItems,
    InvoiceBilling billing,
    InvoiceIssuer issuer,
    InvoiceCompletion completion)
{
    /// <summary>
    /// The error key of the delivery note rules.
    /// </summary>
    public const string NotesField = "delivery_note_ids";

    private const string DefaultCurrency = "EUR";

    /// <summary>
    /// Issues the deferred invoice of delivery notes.
    /// </summary>
    /// <param name="deliveryNoteIds">The delivery notes (duplicates are ignored).</param>
    /// <param name="overrides">What the caller stated for the header of the invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued invoice.</returns>
    /// <exception cref="RequestValidationException">A note is missing, of another customer, not dispatched, already billed, or the
    /// notes are of orders in different currencies (error on "delivery_note_ids").</exception>
    public Task<InvoiceDto> IssueAsync(IReadOnlyList<Guid> deliveryNoteIds, BillingOverrides overrides, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(deliveryNoteIds);
        ArgumentNullException.ThrowIfNull(overrides);
        return IssueCoreAsync(deliveryNoteIds, overrides, cancellationToken);
    }

    private static RequestValidationException Refuse(string message) => RequestValidationException.ForField(NotesField, message);

    private async Task<InvoiceDto> IssueCoreAsync(IReadOnlyList<Guid> deliveryNoteIds, BillingOverrides overrides, CancellationToken cancellationToken)
    {
        var ids = deliveryNoteIds.Distinct().ToList();
        var found = (await notes.ListAsync(n => ids.Contains(n.Id), cancellationToken).ConfigureAwait(false)).OrderBy(n => n.Id).ToList();
        if (found.Count != ids.Count)
        {
            throw Refuse("One or more delivery notes were not found.");
        }

        if (found.Select(n => n.ContactId).Distinct().Skip(1).Any())
        {
            throw Refuse("A deferred invoice collects delivery notes of a single customer.");
        }

        var drafts = new List<InvoiceLineDraft>();
        foreach (var note in found)
        {
            drafts.AddRange(await LinesOfAsync(note, cancellationToken).ConfigureAwait(false));
        }

        if (drafts.Count == 0)
        {
            throw Refuse("Nothing left to invoice.");
        }

        var orderIds = found.Where(n => n.SalesOrderId is not null).Select(n => n.SalesOrderId!.Value).Distinct().ToList();
        var currencies = (await orders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).Select(o => o.Currency).Distinct(StringComparer.Ordinal).ToList();
        if (currencies.Count > 1)
        {
            throw Refuse("A deferred invoice collects delivery notes of orders in a single currency.");
        }

        var currency = currencies.Count == 1 ? currencies[0] : DefaultCurrency;
        var (date, due) = await issuer.HeaderDatesAsync(overrides, cancellationToken).ConfigureAwait(false);
        await issuer.EnsureRateAsync(currency, date, cancellationToken).ConfigureAwait(false);
        var numbers = string.Join(", ", found.Select(n => n.DdtNumber));
        var first = found[0];
        var invoice = await issuer.IssueAsync(
            first.ContactId,
            InvoiceTypes.Standard,
            date,
            currency,
            created =>
            {
                overrides.Apply(created, due, $"Deferred invoice of delivery notes {numbers}");
                created.SetSources(quoteId: null, orderIds.Count == 1 ? orderIds[0] : null, found.Count == 1 ? first.Id : null, proformaId: null, relatedInvoiceId: null);
            },
            drafts,
            cancellationToken).ConfigureAwait(false);
        foreach (var note in found)
        {
            note.ChangeStatus(DeliveryNoteStatus.Invoiced);
            notes.Update(note);
        }

        await billing.RecordBilledAsync(drafts, cancellationToken).ConfigureAwait(false);
        return await completion.CompleteAsync(invoice, "invoiced_from_delivery_notes", first.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<InvoiceLineDraft>> LinesOfAsync(DeliveryNote note, CancellationToken cancellationToken)
    {
        if (!string.Equals(note.Status, DeliveryNoteStatus.Issued, StringComparison.Ordinal))
        {
            throw Refuse($"Delivery note {note.DdtNumber} has not been dispatched.");
        }

        if (string.Equals(note.Type, DeliveryNote.Consignment, StringComparison.Ordinal))
        {
            throw Refuse($"Delivery note {note.DdtNumber} moves consignment goods: they are billed by the consumption declaration.");
        }

        IReadOnlyList<DeliveryNoteItem> lines = [.. (await noteItems.ListAsync(i => i.DeliveryNoteId == note.Id, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Position).ThenBy(i => i.Id)];
        if (await billing.DeliveryNoteBilledAsync(note, lines, cancellationToken).ConfigureAwait(false))
        {
            throw Refuse("This delivery note has already been invoiced.");
        }

        var orderLines = note.SalesOrderId is { } orderId
            ? await orderItems.ListAsync(i => i.SalesOrderId == orderId, cancellationToken).ConfigureAwait(false)
            : [];
        return InvoiceBilling.DeliveryNoteLines(lines, orderLines);
    }
}
