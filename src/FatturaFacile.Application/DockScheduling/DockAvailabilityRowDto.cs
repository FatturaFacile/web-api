// <copyright file="DockAvailabilityRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The availability of one dock.</summary>
/// <param name="Dock">The dock.</param>
/// <param name="DurationMinutes">The duration minutes.</param>
/// <param name="OpenWindows">The open windows.</param>
/// <param name="Slots">The slots.</param>
/// <param name="Bookings">The bookings.</param>
public sealed record DockAvailabilityRowDto(
    DockAvailabilityRefDto Dock, int DurationMinutes, IReadOnlyList<DockWindowDto> OpenWindows, IReadOnlyList<DockWindowDto> Slots, IReadOnlyList<DockBlockDto> Bookings);
