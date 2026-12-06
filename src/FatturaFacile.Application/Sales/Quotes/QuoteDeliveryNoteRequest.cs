// <copyright file="QuoteDeliveryNoteRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.DeliveryNotes;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// The transport data of a delivery note created straight from a quote (Laravel "ConvertToDeliveryNoteRequest"); the
/// delivery note slice interprets it.
/// </summary>
/// <param name="Lines">The quantities to ship; a delivery note created from a quote carries every line of the quote.</param>
/// <param name="WarehouseId">The warehouse the goods leave.</param>
/// <param name="TransportReason">The transport reason.</param>
/// <param name="GoodsAppearance">The appearance of the goods.</param>
/// <param name="PackagesCount">The number of packages.</param>
/// <param name="GrossWeightKg">The gross weight in kilograms (at most two decimals).</param>
/// <param name="NetWeightKg">The net weight in kilograms (at most three decimals).</param>
/// <param name="CarrierName">The carrier name.</param>
/// <param name="CarrierLicensePlate">The license plate of the carrier vehicle.</param>
/// <param name="DepartureTime">The departure time.</param>
/// <param name="ShippingTerms">The shipping terms.</param>
/// <param name="TransportBy">Who transports the goods: sender, recipient or carrier.</param>
/// <param name="Courier">The courier.</param>
/// <param name="TrackingNumber">The tracking number.</param>
/// <param name="ShippingAddress">The shipping address.</param>
/// <param name="ShowPrices">Whether the delivery note prints the prices.</param>
/// <param name="Notes">The notes.</param>
public sealed record QuoteDeliveryNoteRequest(
    IReadOnlyList<decimal>? Lines = null,
    Guid? WarehouseId = null,
    string? TransportReason = null,
    string? GoodsAppearance = null,
    int? PackagesCount = null,
    decimal? GrossWeightKg = null,
    decimal? NetWeightKg = null,
    string? CarrierName = null,
    string? CarrierLicensePlate = null,
    DateTime? DepartureTime = null,
    string? ShippingTerms = null,
    string? TransportBy = null,
    string? Courier = null,
    string? TrackingNumber = null,
    string? ShippingAddress = null,
    bool? ShowPrices = null,
    string? Notes = null)
{
    /// <summary>
    /// Gets the transport data of the request, without the quantities (a quote ships every line).
    /// </summary>
    /// <returns>The transport data.</returns>
    public DeliveryNoteTransport ToTransport() =>
        new(
            WarehouseId,
            TransportReason,
            GoodsAppearance,
            PackagesCount,
            GrossWeightKg,
            NetWeightKg,
            CarrierName,
            CarrierLicensePlate,
            DepartureTime,
            ShippingTerms,
            TransportBy,
            Courier,
            TrackingNumber,
            ShippingAddress,
            ShowPrices,
            Notes);
}
