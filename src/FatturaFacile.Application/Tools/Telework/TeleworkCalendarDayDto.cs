// <copyright file="TeleworkCalendarDayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Telework;

/// <summary>A day of the calendar.</summary>
/// <param name="Date">The day.</param>
/// <param name="Kind">The kind that counts.</param>
/// <param name="DefaultKind">The kind without an entry.</param>
/// <param name="Holiday">Whether it is a public holiday of the canton.</param>
public sealed record TeleworkCalendarDayDto(DateOnly Date, string Kind, string DefaultKind, bool Holiday);
