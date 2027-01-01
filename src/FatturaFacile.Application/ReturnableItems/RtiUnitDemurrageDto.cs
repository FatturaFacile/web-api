// <copyright file="RtiUnitDemurrageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The running demurrage of a unit that is out.</summary>
public sealed record RtiUnitDemurrageDto(
    string MovementNumber,
    DateOnly Since,
    int DaysHeld,
    int FreeDays,
    int GraceDays,
    DateOnly? FreeUntil,
    int DaysRemaining,
    int OverdueDays,
    decimal Accrued,
    decimal DailyRate,
    string Currency);
