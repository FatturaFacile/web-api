// <copyright file="SizeStockDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// The stock of the harnesses of one size for a slot.
/// </summary>
/// <param name="Total">The harnesses in the park and valid on the day.</param>
/// <param name="Booked">The harnesses held by the tickets of the slots that overlap the slot.</param>
/// <param name="Remaining">The harnesses left to book.</param>
public sealed record SizeStockDto(int Total, int Booked, int Remaining);
