// <copyright file="RoutingCalendarDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Routings.Calculation;

/// <summary>The lead time placed on a start instant.</summary>
/// <param name="StartAt">The start.</param>
/// <param name="FinishAt">The finish.</param>
/// <param name="ElapsedMinutes">The elapsed minutes.</param>
public sealed record RoutingCalendarDto(DateTime StartAt, DateTime FinishAt, decimal ElapsedMinutes);
