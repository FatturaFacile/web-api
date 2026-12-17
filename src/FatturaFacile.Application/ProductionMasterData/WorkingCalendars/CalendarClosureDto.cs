// <copyright file="CalendarClosureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>A planned shutdown.</summary>
/// <param name="StartsOn">The first day.</param>
/// <param name="EndsOn">The last day.</param>
/// <param name="Reason">The reason.</param>
public sealed record CalendarClosureDto(DateOnly StartsOn, DateOnly EndsOn, string? Reason);
