// <copyright file="SalesReturnRegistrar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Creates a sales return with its lines: numbered on the gapless return series, in the "requested" status, with a "created"
/// entry on its timeline.
/// </summary>
/// <param name="returns">The return repository.</param>
/// <param name="returnItems">The return line repository.</param>
/// <param name="sequence">The document number series.</param>
/// <param name="events">The document timeline.</param>
public sealed class SalesReturnRegistrar(
    IRepository<SalesReturn> returns,
    IRepository<SalesReturnItem> returnItems,
    IDocumentSequence sequence,
    IDocumentEventRecorder events)
{
    /// <summary>
    /// Creates a return; nothing is saved.
    /// </summary>
    /// <param name="note">The delivery note the goods came with, when any.</param>
    /// <param name="invoice">The invoice the goods came with, when any.</param>
    /// <param name="date">The document date (its year selects the number series).</param>
    /// <param name="reason">The reason of the return.</param>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    /// <param name="lines">The resolved lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return, tracked for insertion.</returns>
    public Task<SalesReturn> RegisterAsync(
        DeliveryNote? note,
        Invoice? invoice,
        DateOnly date,
        string reason,
        string? notes,
        IReadOnlyList<ResolvedReturnLine> lines,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        ArgumentNullException.ThrowIfNull(lines);
        return RegisterCoreAsync(note, invoice, date, reason, notes, lines, cancellationToken);
    }

    private async Task<SalesReturn> RegisterCoreAsync(
        DeliveryNote? note,
        Invoice? invoice,
        DateOnly date,
        string reason,
        string? notes,
        IReadOnlyList<ResolvedReturnLine> lines,
        CancellationToken cancellationToken)
    {
        var number = await sequence.NextAsync(DocumentTypes.SalesReturn, date.Year, cancellationToken).ConfigureAwait(false);
        var contactId = note?.ContactId ?? invoice!.ContactId;
        var created = new SalesReturn(contactId, number.Number, date, reason);
        created.SetSources(note?.SalesOrderId, note?.Id, invoice?.Id, warehouseId: null);
        created.SetNotes(notes);
        await returns.AddAsync(created, cancellationToken).ConfigureAwait(false);
        foreach (var line in lines)
        {
            var item = new SalesReturnItem(created.Id, line.Description, line.Quantity);
            item.SetSources(line.DeliveryNoteItemId, line.InvoiceItemId, line.SalesOrderItemId, line.ProductId);
            item.SetPricing(line.UnitPrice, line.TaxRate, line.DiscountPercentage);
            item.SetHandling(line.Condition, line.Restock);
            await returnItems.AddAsync(item, cancellationToken).ConfigureAwait(false);
        }

        await events.RecordAsync(DocumentTypes.SalesReturn, created.Id, "created", payload: null, cancellationToken).ConfigureAwait(false);
        return created;
    }
}
