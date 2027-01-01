// <copyright file="RtiMovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A custody movement.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="MovementNumber">The movement number.</param>
/// <param name="MovementType">The movement type.</param>
/// <param name="RtiContainerTypeId">The rti container type identifier.</param>
/// <param name="RtiSerializedUnitId">The rti serialized unit identifier.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="WarehouseId">The warehouse identifier.</param>
/// <param name="LinkedDocumentType">The linked document type.</param>
/// <param name="LinkedDocumentId">The linked document identifier.</param>
/// <param name="MovementDate">The movement date.</param>
/// <param name="FreeDaysApplied">The free days applied.</param>
/// <param name="GraceDaysApplied">The grace days applied.</param>
/// <param name="FreeUntilDate">The free until date.</param>
/// <param name="DailyDemurrageRateApplied">The daily demurrage rate applied.</param>
/// <param name="ReplacementUnitPriceApplied">The replacement unit price applied.</param>
/// <param name="Currency">The currency.</param>
/// <param name="RemainingOpenQuantity">The remaining open quantity.</param>
/// <param name="IsFullyClosed">The is fully closed.</param>
/// <param name="HazardClass">The hazard class.</param>
/// <param name="Notes">The notes.</param>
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
    /// <returns>The movement.</returns>
    public static RtiMovementDto From(RtiCustodyMovement m)
    {
        ArgumentNullException.ThrowIfNull(m);
        return new(m.Id, m.MovementNumber, m.MovementType, m.ContainerTypeId, m.UnitId, m.Quantity, m.CounterpartyType, m.CounterpartyId, m.WarehouseId, m.LinkedDocumentType, m.LinkedDocumentId, m.MovementDate, m.FreeDaysApplied, m.GraceDaysApplied, m.FreeUntilDate, m.DailyRateApplied, m.ReplacementPriceApplied, m.Currency, m.RemainingOpenQuantity, m.IsFullyClosed, m.HazardClass, m.Notes);
    }
}
