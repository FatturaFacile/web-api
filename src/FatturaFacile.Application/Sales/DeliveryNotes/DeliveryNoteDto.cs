// <copyright file="DeliveryNoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// A delivery note as exposed by the API (Laravel "DeliveryNoteResource"): the stored columns of this API except
/// "deleted_at", with decimals as fixed-scale strings, plus the contact summary and, when loaded, the lines.
/// </summary>
/// <param name="Id">The delivery note identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="ContactId">The customer contact.</param>
/// <param name="SalesOrderId">The order the note ships.</param>
/// <param name="DdtNumber">The number taken from the delivery note series.</param>
/// <param name="Date">The document date.</param>
/// <param name="TransportReason">The transport reason.</param>
/// <param name="GoodsAppearance">The appearance of the goods.</param>
/// <param name="PackagesCount">The number of packages.</param>
/// <param name="GrossWeightKg">The gross weight, serialized with two decimals.</param>
/// <param name="NetWeightKg">The net weight, serialized with two decimals.</param>
/// <param name="CarrierName">The carrier name.</param>
/// <param name="CarrierLicensePlate">The license plate of the carrier vehicle.</param>
/// <param name="DepartureTime">The departure time.</param>
/// <param name="Notes">The notes.</param>
/// <param name="ShippingAddress">The shipping address.</param>
/// <param name="Courier">The courier.</param>
/// <param name="TrackingNumber">The tracking number.</param>
/// <param name="ShippingTerms">The shipping terms.</param>
/// <param name="TransportBy">Who transports the goods.</param>
/// <param name="WarehouseId">The warehouse the goods leave.</param>
/// <param name="ShowPrices">Whether the note prints the prices.</param>
/// <param name="Status">The document status.</param>
/// <param name="ShippingStatus">Where the goods are.</param>
/// <param name="ShippedAt">The time the goods left.</param>
/// <param name="DeliveredAt">The time the customer received the goods.</param>
/// <param name="Type">The type of the note.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="DeletedBy">The deleting user, always empty for a visible row.</param>
/// <param name="Contact">The customer summary, omitted when it is not loaded.</param>
/// <param name="Items">The lines, omitted when they are not loaded.</param>
public sealed record DeliveryNoteDto(
    Guid Id,
    Guid? TenantId,
    Guid ContactId,
    Guid? SalesOrderId,
    string DdtNumber,
    DateOnly Date,
    string TransportReason,
    string GoodsAppearance,
    int PackagesCount,
    [property: FixedScaleDecimal(2)] decimal? GrossWeightKg,
    [property: FixedScaleDecimal(2)] decimal? NetWeightKg,
    string? CarrierName,
    string? CarrierLicensePlate,
    DateTime? DepartureTime,
    string? Notes,
    string? ShippingAddress,
    string? Courier,
    string? TrackingNumber,
    string? ShippingTerms,
    string? TransportBy,
    Guid? WarehouseId,
    bool ShowPrices,
    string Status,
    string ShippingStatus,
    DateTime? ShippedAt,
    DateTime? DeliveredAt,
    string Type,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    Guid? DeletedBy,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] DeliveryNoteContactDto? Contact = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<DeliveryNoteItemDto>? Items = null);
