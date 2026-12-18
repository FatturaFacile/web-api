// <copyright file="RpOverloadWeekDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>A week booked above the net capacity.</summary>
/// <param name="WeekStart">The Monday of the week.</param>
/// <param name="LoadPercent">The load, in percent.</param>
public sealed record RpOverloadWeekDto(DateOnly WeekStart, decimal LoadPercent);
