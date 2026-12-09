// <copyright file="PpeAlertsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// The expiry alerts of the register.
/// </summary>
/// <param name="Items">The alerts by serial code.</param>
/// <param name="Counts">The totals.</param>
/// <param name="DailyCheckDoneToday">Whether the opening check of today is recorded.</param>
public sealed record PpeAlertsDto(IReadOnlyList<PpeAlertDto> Items, PpeAlertCountsDto Counts, bool DailyCheckDoneToday);
