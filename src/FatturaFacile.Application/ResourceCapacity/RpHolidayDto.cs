// <copyright file="RpHolidayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>A holiday of a working location.</summary>
/// <param name="Date">The day.</param>
/// <param name="Name">The name.</param>
/// <param name="DayFraction">The fraction of the day off.</param>
public sealed record RpHolidayDto(DateOnly Date, string Name, decimal DayFraction);
