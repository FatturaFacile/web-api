// <copyright file="DeliveryNoteTransport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// The transport data printed on a delivery note (Laravel "ConvertToDeliveryNoteRequest" without the lines); every
/// value is optional.
/// </summary>
/// <param name="WarehouseId">The warehouse the goods leave.</param>
/// <param name="TransportReason">The transport reason; the default reason when not given.</param>
/// <param name="GoodsAppearance">The appearance of the goods; the default appearance when not given.</param>
/// <param name="PackagesCount">The number of packages; one when not given.</param>
/// <param name="GrossWeightKg">The gross weight in kilograms (at most two decimals).</param>
/// <param name="NetWeightKg">The net weight in kilograms (at most three decimals).</param>
/// <param name="CarrierName">The carrier name.</param>
/// <param name="CarrierLicensePlate">The license plate of the carrier vehicle.</param>
/// <param name="DepartureTime">The departure time; the issue time when not given.</param>
/// <param name="ShippingTerms">The shipping terms.</param>
/// <param name="TransportBy">Who transports the goods: sender, recipient or carrier.</param>
/// <param name="Courier">The courier.</param>
/// <param name="TrackingNumber">The tracking number.</param>
/// <param name="ShippingAddress">The shipping address; the one of the order when not given.</param>
/// <param name="ShowPrices">Whether the note prints the prices; false when not given.</param>
/// <param name="Notes">The notes; the ones of the quote when not given.</param>
public sealed record DeliveryNoteTransport(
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
    string? Notes = null);
