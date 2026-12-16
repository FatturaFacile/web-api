// <copyright file="PackingListParcelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// A parcel on the packing list.
/// </summary>
/// <param name="ParcelId">The parcel.</param>
/// <param name="ParcelNumber">The number of the parcel.</param>
/// <param name="SsccCode">The SSCC.</param>
/// <param name="TrackingNumber">The tracking number.</param>
/// <param name="PackagingTypeCode">The carton type.</param>
/// <param name="WeightKg">The weight: weighed, else computed.</param>
/// <param name="Items">The content.</param>
public sealed record PackingListParcelDto(
    Guid ParcelId,
    int ParcelNumber,
    string? SsccCode,
    string? TrackingNumber,
    string? PackagingTypeCode,
    decimal WeightKg,
    IReadOnlyList<PackingListItemDto> Items);
