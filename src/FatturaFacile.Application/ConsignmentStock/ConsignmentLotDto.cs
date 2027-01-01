// <copyright file="ConsignmentLotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// A lot position with its traffic light.
/// </summary>
public sealed record ConsignmentLotDto
{
    /// <summary>Gets the identifier.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the agreement.</summary>
    public required Guid AgreementId { get; init; }

    /// <summary>Gets the partner name.</summary>
    public string? PartnerName { get; init; }

    /// <summary>Gets the direction.</summary>
    public string? Direction { get; init; }

    /// <summary>Gets our delivery note.</summary>
    public Guid? SourceDeliveryNoteDdtId { get; init; }

    /// <summary>Gets the delivery note number.</summary>
    public string? DdtNumber { get; init; }

    /// <summary>Gets the delivery note date.</summary>
    public DateOnly? DdtDate { get; init; }

    /// <summary>Gets the delivery date.</summary>
    public required DateOnly DeliveryDate { get; init; }

    /// <summary>Gets the statutory deadline.</summary>
    [JsonPropertyName("statutory_1year_deadline_date")]
    public required DateOnly StatutoryDeadlineDate { get; init; }

    /// <summary>Gets the days left.</summary>
    public required int DaysRemaining { get; init; }

    /// <summary>Gets the traffic light.</summary>
    public required string TrafficLight { get; init; }

    /// <summary>Gets the product.</summary>
    public required Guid ProductId { get; init; }

    /// <summary>Gets the product name.</summary>
    public string? ProductName { get; init; }

    /// <summary>Gets the SKU.</summary>
    public string? Sku { get; init; }

    /// <summary>Gets the batch or serial number.</summary>
    public string? BatchOrSerialNumber { get; init; }

    /// <summary>Gets the delivered quantity.</summary>
    public required decimal InitialDeliveredQty { get; init; }

    /// <summary>Gets the consumed quantity.</summary>
    public required decimal ConsumedInvoicedQty { get; init; }

    /// <summary>Gets the returned quantity.</summary>
    public required decimal ReturnedToMainStockQty { get; init; }

    /// <summary>Gets the open quantity.</summary>
    public required decimal RemainingOpenQtyAtPartner { get; init; }

    /// <summary>Gets the agreed price.</summary>
    public required decimal AgreedUnitPriceAtDelivery { get; init; }

    /// <summary>Gets the currency.</summary>
    public required string Currency { get; init; }

    /// <summary>Gets the tax rate.</summary>
    public required decimal TaxRate { get; init; }

    /// <summary>Gets the status.</summary>
    public required string Status { get; init; }
}
