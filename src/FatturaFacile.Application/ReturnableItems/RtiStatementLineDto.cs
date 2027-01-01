// <copyright file="RtiStatementLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>One open custody of a statement.</summary>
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
