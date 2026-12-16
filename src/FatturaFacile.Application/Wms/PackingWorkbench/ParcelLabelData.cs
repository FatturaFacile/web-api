// <copyright file="ParcelLabelData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The data one carrier label is printed from.
/// </summary>
/// <param name="Sender">The sender.</param>
/// <param name="Recipient">The customer.</param>
/// <param name="AddressLines">The shipping address.</param>
/// <param name="OrderNumber">The number of the order.</param>
/// <param name="WaveNumber">The number of the wave, null outside a wave.</param>
/// <param name="ParcelNumber">The number of the parcel.</param>
/// <param name="ParcelCount">The number of parcels of the order.</param>
/// <param name="WeightKg">The weight of the parcel.</param>
/// <param name="Sscc">The SSCC.</param>
/// <param name="Tracking">The tracking number, once the delivery note is issued.</param>
public sealed record ParcelLabelData(
    string Sender,
    string Recipient,
    IReadOnlyList<string> AddressLines,
    string OrderNumber,
    string? WaveNumber,
    int ParcelNumber,
    int ParcelCount,
    decimal WeightKg,
    string Sscc,
    string? Tracking);
