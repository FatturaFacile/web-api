// <copyright file="WeighbridgeReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Presents the weighbridge entities.
/// </summary>
public static class WeighbridgeReader
{
    /// <summary>
    /// Presents a vehicle card.
    /// </summary>
    /// <param name="v">The card.</param>
    /// <returns>The DTO.</returns>
    public static WeighbridgeVehicleDto Vehicle(WeighbridgeVehicle v)
    {
        ArgumentNullException.ThrowIfNull(v);
        return new WeighbridgeVehicleDto(
            v.Id,
            v.LicensePlate,
            v.CardNumber,
            v.ContactId,
            v.StoredTareKg,
            v.TareRecordedOn?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            v.Notes,
            v.IsActive,
            v.CreatedAt,
            v.UpdatedAt);
    }

    /// <summary>
    /// Presents a device reading.
    /// </summary>
    /// <param name="r">The reading.</param>
    /// <returns>The DTO.</returns>
    public static WeighbridgeReadingDto Reading(WeighbridgeReading r)
    {
        ArgumentNullException.ThrowIfNull(r);
        return new WeighbridgeReadingDto(r.Id, r.DeviceCode, r.WeightKg, r.IsStable, r.ReadAt, r.CreatedAt);
    }
}
