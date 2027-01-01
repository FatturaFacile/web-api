// <copyright file="RtiBillingLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>One billing line.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="MovementId">The movement identifier.</param>
/// <param name="AllocationId">The allocation identifier.</param>
/// <param name="RtiSerializedUnitId">The rti serialized unit identifier.</param>
/// <param name="RtiContainerTypeId">The rti container type identifier.</param>
/// <param name="Description">The description.</param>
/// <param name="DaysHeld">The days held.</param>
/// <param name="FreeDaysDeducted">The free days deducted.</param>
/// <param name="BillableDays">The billable days.</param>
/// <param name="DailyRate">The daily rate.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="LineTotal">The line total.</param>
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
    /// <returns>The billing line.</returns>
    public static RtiBillingLineDto From(RtiDemurrageBillingLine l)
    {
        ArgumentNullException.ThrowIfNull(l);
        return new(l.Id, l.MovementId, l.AllocationId, l.UnitId, l.ContainerTypeId, l.Description, l.DaysHeld, l.FreeDaysDeducted, l.BillableDays, l.DailyRate, l.Quantity, l.LineTotal);
    }
}
