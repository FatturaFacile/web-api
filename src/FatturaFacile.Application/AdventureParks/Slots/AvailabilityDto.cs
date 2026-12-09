// <copyright file="AvailabilityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// The slots of a day with their stock.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Slots">The slots by start time.</param>
public sealed record AvailabilityDto(DateOnly Date, IReadOnlyList<SlotAvailabilityDto> Slots);
