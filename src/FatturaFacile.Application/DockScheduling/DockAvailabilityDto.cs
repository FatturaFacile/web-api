// <copyright file="DockAvailabilityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The availability matrix of a day.</summary>
/// <param name="Date">The date.</param>
/// <param name="DurationMinutes">The duration minutes.</param>
/// <param name="Docks">The docks.</param>
public sealed record DockAvailabilityDto(
    DateOnly Date, int DurationMinutes, IReadOnlyList<DockAvailabilityRowDto> Docks);
