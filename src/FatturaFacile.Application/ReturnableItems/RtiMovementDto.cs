// <copyright file="RtiMovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A custody movement.</summary>
public sealed record RtiMovementDto(
    Guid Id,
    string MovementNumber,
    string MovementType,
    Guid RtiContainerTypeId,
    Guid? RtiSerializedUnitId,
    decimal Quantity,
    string? CounterpartyType,
    Guid? CounterpartyId,
    Guid? WarehouseId,
    string? LinkedDocumentType,
    Guid? LinkedDocumentId,
    DateOnly MovementDate,
    int FreeDaysApplied,
    int GraceDaysApplied,
    DateOnly? FreeUntilDate,
    decimal DailyDemurrageRateApplied,
    decimal? ReplacementUnitPriceApplied,
    string Currency,
    decimal RemainingOpenQuantity,
    bool IsFullyClosed,
    string? HazardClass,
    string? Notes)
{
    /// <summary>The view of a movement.</summary>
    /// <param name="m">The m.</param>
    /// <returns>The result.</returns>
    public static RtiMovementDto From(RtiCustodyMovement m)
    {
        ArgumentNullException.ThrowIfNull(m);
        return new(m.Id, m.MovementNumber, m.MovementType, m.ContainerTypeId, m.UnitId, m.Quantity, m.CounterpartyType, m.CounterpartyId, m.WarehouseId, m.LinkedDocumentType, m.LinkedDocumentId, m.MovementDate, m.FreeDaysApplied, m.GraceDaysApplied, m.FreeUntilDate, m.DailyRateApplied, m.ReplacementPriceApplied, m.Currency, m.RemainingOpenQuantity, m.IsFullyClosed, m.HazardClass, m.Notes);
    }
}
