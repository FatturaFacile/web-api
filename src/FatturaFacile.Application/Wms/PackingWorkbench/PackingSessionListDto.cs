// <copyright file="PackingSessionListDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The packing list of an order: what sits in each parcel.
/// </summary>
/// <param name="OrderNumber">The order.</param>
/// <param name="Customer">The customer.</param>
/// <param name="AddressLines">The shipping address.</param>
/// <param name="DeliveryNoteNumber">The delivery note, once issued.</param>
/// <param name="ParcelCount">The number of parcels.</param>
/// <param name="TotalWeightKg">The weight of all the parcels.</param>
/// <param name="Parcels">The parcels with their content.</param>
public sealed record PackingSessionListDto(
    string OrderNumber,
    string Customer,
    IReadOnlyList<string> AddressLines,
    string? DeliveryNoteNumber,
    int ParcelCount,
    decimal TotalWeightKg,
    IReadOnlyList<PackingListParcelDto> Parcels);
