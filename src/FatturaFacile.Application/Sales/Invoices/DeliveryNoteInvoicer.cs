// <copyright file="DeliveryNoteInvoicer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Invoices a delivery note, once (Laravel "ConvertToInvoice::fromDeliveryNote" over the invoicing of delivery notes): the
/// invoice carries the lines of the note (a line that kept the price of its order line takes the discount of that line too),
/// bills the order lines by the delivered quantities and the note ends invoiced. The invoice is dated today on the calendar
/// of the company, due in thirty days, and takes the currency of the order of the note.
/// </summary>
/// <param name="notes">The delivery note repository.</param>
/// <param name="noteItems">The delivery note line repository.</param>
/// <param name="orders">The order repository.</param>
/// <param name="orderItems">The order line repository.</param>
/// <param name="billing">The billing lines.</param>
/// <param name="issuer">The service that numbers and issues a document.</param>
/// <param name="completion">The service that completes the creation of an invoice.</param>
public sealed class DeliveryNoteInvoicer(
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
    public const string NoteField = "delivery_note";

    private const string DefaultCurrency = "EUR";

    /// <summary>
    /// Invoices a delivery note.
    /// </summary>
    /// <param name="noteId">The delivery note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued invoice.</returns>
    /// <exception cref="EntityNotFoundException">The delivery note does not exist.</exception>
    /// <exception cref="RequestValidationException">The note was already invoiced or has no lines (error on "delivery_note").</exception>
    public Task<InvoiceDto> InvoiceAsync(Guid noteId, CancellationToken cancellationToken) =>
        InvoiceAsync(noteId, BillingOverrides.None, cancellationToken);

    /// <summary>
    /// Invoices a delivery note with what the caller stated for the header of the invoice.
    /// </summary>
    /// <param name="noteId">The delivery note.</param>
    /// <param name="overrides">What the caller stated for the header of the invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued invoice.</returns>
    /// <exception cref="EntityNotFoundException">The delivery note does not exist.</exception>
    /// <exception cref="RequestValidationException">The note was already invoiced or has no lines (error on "delivery_note").</exception>
    public async Task<InvoiceDto> InvoiceAsync(Guid noteId, BillingOverrides overrides, CancellationToken cancellationToken)
    {
        var note = await notes.GetByIdAsync(noteId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DeliveryNote), noteId);
        if (string.Equals(note.Type, DeliveryNote.Consignment, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField(NoteField, "Consignment goods are billed by the consumption declaration.");
        }

        IReadOnlyList<DeliveryNoteItem> lines = [.. (await noteItems.ListAsync(i => i.DeliveryNoteId == noteId, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Position).ThenBy(i => i.Id)];
        if (string.Equals(note.Status, DeliveryNoteStatus.Invoiced, StringComparison.Ordinal)
            || await billing.DeliveryNoteBilledAsync(note, lines, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField(NoteField, "This delivery note has already been invoiced.");
        }

        var order = note.SalesOrderId is { } orderId ? await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false) : null;
        var orderLines = await LoadOrderLinesAsync(order, cancellationToken).ConfigureAwait(false);
        var drafts = InvoiceBilling.DeliveryNoteLines(lines, orderLines);
        if (drafts.Count == 0)
        {
            throw RequestValidationException.ForField(NoteField, "Nothing left to invoice.");
        }

        var (date, due) = await issuer.HeaderDatesAsync(overrides, cancellationToken).ConfigureAwait(false);
        var defaultNotes = string.IsNullOrWhiteSpace(note.Notes) ? $"Generated from Delivery Note {note.DdtNumber}" : note.Notes;
        var invoice = await issuer.IssueAsync(
            note.ContactId,
            InvoiceTypes.Standard,
            date,
            order?.Currency ?? DefaultCurrency,
            created =>
            {
                overrides.Apply(created, due, defaultNotes);
                created.SetSources(quoteId: null, note.SalesOrderId, note.Id, proformaId: null, relatedInvoiceId: null);
            },
            drafts,
            cancellationToken).ConfigureAwait(false);
        note.ChangeStatus(DeliveryNoteStatus.Invoiced);
        notes.Update(note);
        await billing.RecordBilledAsync(drafts, cancellationToken).ConfigureAwait(false);
        return await completion.CompleteAsync(invoice, "invoiced_from_delivery_note", note.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<SalesOrderItem>> LoadOrderLinesAsync(SalesOrder? order, CancellationToken cancellationToken)
    {
        return order is null
            ? []
            : await orderItems.ListAsync(i => i.SalesOrderId == order.Id, cancellationToken).ConfigureAwait(false);
    }
}
