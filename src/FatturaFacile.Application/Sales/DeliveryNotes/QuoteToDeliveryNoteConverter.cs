// <copyright file="QuoteToDeliveryNoteConverter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Ships an acceptable quote straight away, without an order (Laravel "ConvertQuoteToDeliveryNote"): the delivery note
/// is numbered on the delivery note series, dated today on the calendar of the company, carries every line of the quote
/// at its unit price and the notes of the quote, and is issued at once; the quote ends accepted. Stock movements belong
/// to the inventory module, which is not ported yet.
/// </summary>
/// <param name="registrar">The delivery note registrar.</param>
/// <param name="noteLines">The delivery note line store.</param>
/// <param name="dispatcher">The service that issues a note.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="events">The document timeline.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class QuoteToDeliveryNoteConverter(
    DeliveryNoteRegistrar registrar,
    DeliveryNoteLineStore noteLines,
    DeliveryNoteDispatcher dispatcher,
    ITenantCalendar calendar,
    IDocumentEventRecorder events,
    DeliveryNoteAssembler assembler,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Creates and issues the delivery note of a quote; the quote must already have passed the conversion guard.
    /// </summary>
    /// <param name="quote">The tracked quote.</param>
    /// <param name="items">The lines of the quote.</param>
    /// <param name="request">The transport data (its quantities are ignored: every line ships).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created delivery note.</returns>
    public Task<QuoteConversionOutcome> ConvertAsync(Quote quote, IReadOnlyList<QuoteItem> items, QuoteDeliveryNoteRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(request);
        return ConvertCoreAsync(quote, items, request, cancellationToken);
    }

    private static DeliveryNoteLineInput ToLine(QuoteItem item) =>
        new(SalesOrderItemId: null, item.ProductId, item.Description, item.Quantity, item.UnitPrice, item.TaxRate, Uom: null);

    private async Task<QuoteConversionOutcome> ConvertCoreAsync(Quote quote, IReadOnlyList<QuoteItem> items, QuoteDeliveryNoteRequest request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var note = await registrar.RegisterAsync(quote.ContactId, today, salesOrderId: null, request.ToTransport(), fallbackShippingAddress: null, quote.Notes, cancellationToken).ConfigureAwait(false);
        await noteLines.AddAsync(note, [.. items.Select(ToLine)], cancellationToken).ConfigureAwait(false);
        await dispatcher.DispatchAsync(note, cancellationToken).ConfigureAwait(false);

        quote.ChangeStatus(QuoteStatus.Accepted);
        await events.RecordAsync(
            DocumentTypes.Quote,
            quote.Id,
            "converted_to_delivery_note",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["delivery_note_id"] = note.Id },
            cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var document = await assembler.AssembleAsync(note, withContact: false, cancellationToken).ConfigureAwait(false);
        return new QuoteConversionOutcome(note.Id, DeliveryNoteJson.ToElement(document));
    }
}
