// <copyright file="RtiUnitDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A serialized unit.</summary>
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
    /// <param name="u">The u.</param>
    /// <returns>The result.</returns>
    public static RtiUnitDto From(RtiSerializedUnit u)
    {
        ArgumentNullException.ThrowIfNull(u);
        return new(u.Id, u.ContainerTypeId, u.SerialNumber, u.QrCode, u.RfidEpc, u.Status, u.HolderType, u.HolderId, u.WarehouseId, u.LastProductId, u.LastHazardClass, u.Allergens(), u.TotalCyclesCount, u.CyclesSinceLastSanitation, u.LastSanitizedOn, u.NextSanitationDueOn, u.LastInspectionOn, u.NextInspectionDueOn, u.LastMovementOn, u.Notes);
    }
}
