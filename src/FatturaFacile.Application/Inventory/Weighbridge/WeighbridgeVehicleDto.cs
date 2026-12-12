// <copyright file="WeighbridgeVehicleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// A vehicle card of the weighbridge.
/// </summary>
/// <param name="Id">The card.</param>
/// <param name="LicensePlate">The licence plate.</param>
/// <param name="CardNumber">The card number.</param>
/// <param name="ContactId">The owner.</param>
/// <param name="StoredTareKg">The stored tare in kg.</param>
/// <param name="TareRecordedOn">The day the tare was recorded (yyyy-MM-dd).</param>
/// <param name="Notes">The notes.</param>
/// <param name="IsActive">Whether the card is in use.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it last changed.</param>
public sealed record WeighbridgeVehicleDto(
    Guid Id,
    string LicensePlate,
    string? CardNumber,
    Guid? ContactId,
    decimal? StoredTareKg,
    string? TareRecordedOn,
    string? Notes,
    bool IsActive,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
