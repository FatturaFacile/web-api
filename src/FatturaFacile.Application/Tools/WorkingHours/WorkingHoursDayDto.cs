// <copyright file="WorkingHoursDayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.WorkingHours;

/// <summary>A day of the period.</summary>
/// <param name="Date">The day.</param>
/// <param name="Weekend">Whether it is a Saturday or Sunday.</param>
/// <param name="Holiday">Whether it is a public holiday of the canton.</param>
/// <param name="Status">What the entry says, see <see cref="WorkingHoursStatuses"/>.</param>
/// <param name="Minutes">The worked minutes; <see langword="null"/> when the day is not counted.</param>
public sealed record WorkingHoursDayDto(DateOnly Date, bool Weekend, bool Holiday, string Status, int? Minutes);
