// <copyright file="DeliveryNoteRegistrar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Registers a new draft delivery note: the number is taken from the gapless delivery note series of the document year,
/// the transport data is applied and the note is tracked for insertion (Laravel "DeliveryFulfillmentService::insertHeader").
/// </summary>
/// <param name="notes">The delivery note repository.</param>
/// <param name="sequence">The document number series.</param>
public sealed class DeliveryNoteRegistrar(IRepository<DeliveryNote> notes, IDocumentSequence sequence)
{
    /// <summary>
    /// Creates a draft note; nothing is saved.
    /// </summary>
    /// <param name="contactId">The customer contact.</param>
    /// <param name="date">The document date (its year selects the number series).</param>
    /// <param name="salesOrderId">The order the note ships, when any.</param>
    /// <param name="transport">The transport data.</param>
    /// <param name="fallbackShippingAddress">The shipping address used when the transport data has none.</param>
    /// <param name="fallbackNotes">The notes used when the transport data has none.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The note, tracked for insertion.</returns>
    public Task<DeliveryNote> RegisterAsync(
        Guid contactId,
        DateOnly date,
        Guid? salesOrderId,
        DeliveryNoteTransport transport,
        string? fallbackShippingAddress,
        string? fallbackNotes,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transport);
        return RegisterCoreAsync(contactId, date, salesOrderId, transport, fallbackShippingAddress, fallbackNotes, cancellationToken);
    }

    private async Task<DeliveryNote> RegisterCoreAsync(
        Guid contactId,
        DateOnly date,
        Guid? salesOrderId,
        DeliveryNoteTransport transport,
        string? fallbackShippingAddress,
        string? fallbackNotes,
        CancellationToken cancellationToken)
    {
        var number = await sequence.NextAsync(DocumentTypes.DeliveryNote, date.Year, cancellationToken).ConfigureAwait(false);
        var note = new DeliveryNote(contactId, number.Number, date);
        if (salesOrderId is { } orderId)
        {
            note.LinkOrder(orderId);
        }

        note.SetTransportDetails(transport.TransportReason, transport.GoodsAppearance, transport.PackagesCount);
        note.SetWeights(transport.GrossWeightKg, transport.NetWeightKg);
        note.SetCarrier(transport.CarrierName, transport.CarrierLicensePlate, transport.Courier, transport.TrackingNumber);
        note.SetShipping(transport.DepartureTime, transport.ShippingTerms, transport.TransportBy, transport.ShippingAddress ?? fallbackShippingAddress, transport.WarehouseId);
        note.SetShowPrices(transport.ShowPrices ?? false);
        note.SetNotes(transport.Notes ?? fallbackNotes);
        await notes.AddAsync(note, cancellationToken).ConfigureAwait(false);
        return note;
    }
}
