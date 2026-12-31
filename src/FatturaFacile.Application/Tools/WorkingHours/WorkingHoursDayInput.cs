// <copyright file="WorkingHoursDayInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.WorkingHours;

/// <summary>The entry of a day.</summary>
/// <param name="Date">The day the shift starts.</param>
/// <param name="Start">The start time, "H:mm".</param>
/// <param name="End">The end time, "H:mm"; before the start for a night shift.</param>
/// <param name="PauseMinutes">The unpaid break in minutes.</param>
public sealed record WorkingHoursDayInput(DateOnly? Date, string? Start, string? End, int? PauseMinutes);
