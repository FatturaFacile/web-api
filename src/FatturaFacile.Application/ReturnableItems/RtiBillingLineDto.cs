// <copyright file="RtiBillingLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>One billing line.</summary>
public sealed record RtiBillingLineDto(
    Guid Id,
    Guid? MovementId,
    Guid? AllocationId,
    Guid? RtiSerializedUnitId,
    Guid RtiContainerTypeId,
    string Description,
    int DaysHeld,
    int FreeDaysDeducted,
    int BillableDays,
    decimal DailyRate,
    decimal Quantity,
    decimal LineTotal)
{
    /// <summary>The view of a line.</summary>
    /// <param name="l">The l.</param>
    /// <returns>The result.</returns>
    public static RtiBillingLineDto From(RtiDemurrageBillingLine l)
    {
        ArgumentNullException.ThrowIfNull(l);
        return new(l.Id, l.MovementId, l.AllocationId, l.UnitId, l.ContainerTypeId, l.Description, l.DaysHeld, l.FreeDaysDeducted, l.BillableDays, l.DailyRate, l.Quantity, l.LineTotal);
    }
}
