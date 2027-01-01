// <copyright file="RtiStatementLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>One open custody of a statement.</summary>
/// <param name="MovementId">The movement identifier.</param>
/// <param name="MovementNumber">The movement number.</param>
/// <param name="ContainerTypeId">The container type identifier.</param>
/// <param name="ContainerTypeCode">The container type code.</param>
/// <param name="ContainerTypeName">The container type name.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="Since">The since.</param>
/// <param name="FreeDays">The free days.</param>
/// <param name="FreeUntil">The free until.</param>
/// <param name="DaysHeld">The days held.</param>
/// <param name="DaysRemaining">The days remaining.</param>
/// <param name="OverdueDays">The overdue days.</param>
/// <param name="IsOverdue">The is overdue.</param>
/// <param name="DailyRate">The daily rate.</param>
/// <param name="Accrued">The accrued.</param>
/// <param name="Currency">The currency.</param>
public sealed record RtiStatementLineDto(
    Guid MovementId,
    string MovementNumber,
    Guid ContainerTypeId,
    string ContainerTypeCode,
    string ContainerTypeName,
    string? SerialNumber,
    decimal Quantity,
    DateOnly Since,
    int FreeDays,
    DateOnly? FreeUntil,
    int DaysHeld,
    int DaysRemaining,
    int OverdueDays,
    bool IsOverdue,
    decimal DailyRate,
    decimal Accrued,
    string Currency);
