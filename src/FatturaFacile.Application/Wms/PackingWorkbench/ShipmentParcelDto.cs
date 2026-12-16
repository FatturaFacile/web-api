// <copyright file="ShipmentParcelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// A parcel of a packed order; the label itself is downloaded from the label route.
/// </summary>
public sealed record ShipmentParcelDto
{
    /// <summary>Gets the parcel.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the packing session.</summary>
    public Guid PackingSessionId { get; init; }

    /// <summary>Gets the sales order.</summary>
    public Guid SalesOrderId { get; init; }

    /// <summary>Gets the delivery note.</summary>
    public Guid? DeliveryNoteId { get; init; }

    /// <summary>Gets the number of the parcel within the session.</summary>
    public int ParcelNumber { get; init; }

    /// <summary>Gets the SSCC.</summary>
    public string? SsccCode { get; init; }

    /// <summary>Gets the tracking number.</summary>
    public string? TrackingNumber { get; init; }

    /// <summary>Gets the carton type.</summary>
    public string? PackagingTypeCode { get; init; }

    /// <summary>Gets the length.</summary>
    public decimal? LengthCm { get; init; }

    /// <summary>Gets the width.</summary>
    public decimal? WidthCm { get; init; }

    /// <summary>Gets the height.</summary>
    public decimal? HeightCm { get; init; }

    /// <summary>Gets the weight computed from the content.</summary>
    public decimal TheoreticalWeightKg { get; init; }

    /// <summary>Gets the weighed weight.</summary>
    public decimal? ActualWeightKg { get; init; }

    /// <summary>Gets where the weight comes from.</summary>
    public string WeightSource { get; init; } = string.Empty;

    /// <summary>Gets the format of the carrier label.</summary>
    public string? CarrierLabelFormat { get; init; }

    /// <summary>Gets a value indicating whether the parcel has a label.</summary>
    public bool HasLabel { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets when the parcel was closed.</summary>
    public DateTime? PackedAt { get; init; }

    /// <summary>Gets the content.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ParcelItemDto>? Items { get; init; }
}
