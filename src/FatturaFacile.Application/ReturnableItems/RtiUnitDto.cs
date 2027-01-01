// <copyright file="RtiUnitDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A serialized unit.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="RtiContainerTypeId">The rti container type identifier.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="QrCode">The qr code.</param>
/// <param name="RfidEpc">The rfid epc.</param>
/// <param name="Status">The status.</param>
/// <param name="CurrentHolderType">The current holder type.</param>
/// <param name="CurrentHolderId">The current holder identifier.</param>
/// <param name="CurrentWarehouseId">The current warehouse identifier.</param>
/// <param name="LastContainedProductId">The last contained product identifier.</param>
/// <param name="LastContainedHazardClass">The last contained hazard class.</param>
/// <param name="AllergenFlags">The allergen flags.</param>
/// <param name="TotalCyclesCount">The total cycles count.</param>
/// <param name="CyclesSinceLastSanitation">The cycles since last sanitation.</param>
/// <param name="LastSanitizedAt">The last sanitized at.</param>
/// <param name="NextSanitationDueAt">The next sanitation due at.</param>
/// <param name="LastInspectionAt">The last inspection at.</param>
/// <param name="NextInspectionDueAt">The next inspection due at.</param>
/// <param name="LastMovementAt">The last movement at.</param>
/// <param name="Notes">The notes.</param>
public sealed record RtiUnitDto(
    Guid Id,
    Guid RtiContainerTypeId,
    string SerialNumber,
    string? QrCode,
    string? RfidEpc,
    string Status,
    string CurrentHolderType,
    Guid? CurrentHolderId,
    Guid? CurrentWarehouseId,
    Guid? LastContainedProductId,
    string? LastContainedHazardClass,
    IReadOnlyList<string> AllergenFlags,
    int TotalCyclesCount,
    int CyclesSinceLastSanitation,
    DateOnly? LastSanitizedAt,
    DateOnly? NextSanitationDueAt,
    DateOnly? LastInspectionAt,
    DateOnly? NextInspectionDueAt,
    DateOnly? LastMovementAt,
    string? Notes)
{
    /// <summary>The view of a unit.</summary>
    /// <param name="u">Serialized unit.</param>
    /// <returns>The unit.</returns>
    public static RtiUnitDto From(RtiSerializedUnit u)
    {
        ArgumentNullException.ThrowIfNull(u);
        return new(u.Id, u.ContainerTypeId, u.SerialNumber, u.QrCode, u.RfidEpc, u.Status, u.HolderType, u.HolderId, u.WarehouseId, u.LastProductId, u.LastHazardClass, u.Allergens(), u.TotalCyclesCount, u.CyclesSinceLastSanitation, u.LastSanitizedOn, u.NextSanitationDueOn, u.LastInspectionOn, u.NextInspectionDueOn, u.LastMovementOn, u.Notes);
    }
}
