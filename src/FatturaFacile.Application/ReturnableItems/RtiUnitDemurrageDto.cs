// <copyright file="RtiUnitDemurrageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The running demurrage of a unit that is out.</summary>
/// <param name="MovementNumber">The movement number.</param>
/// <param name="Since">The since.</param>
/// <param name="DaysHeld">The days held.</param>
/// <param name="FreeDays">The free days.</param>
/// <param name="GraceDays">The grace days.</param>
/// <param name="FreeUntil">The free until.</param>
/// <param name="DaysRemaining">The days remaining.</param>
/// <param name="OverdueDays">The overdue days.</param>
/// <param name="Accrued">The accrued.</param>
/// <param name="DailyRate">The daily rate.</param>
/// <param name="Currency">The currency.</param>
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
