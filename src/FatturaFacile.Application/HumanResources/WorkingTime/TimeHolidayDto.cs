// <copyright file="TimeHolidayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>A public holiday.</summary>
/// <param name="Date">The day ("yyyy-MM-dd").</param>
/// <param name="Name">The name.</param>
/// <param name="DayFraction">The part of the day that is a holiday.</param>
public sealed record TimeHolidayDto(string Date, string Name, decimal DayFraction);
