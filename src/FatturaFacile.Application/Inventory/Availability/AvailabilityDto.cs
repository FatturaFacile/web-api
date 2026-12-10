// <copyright file="AvailabilityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Availability;

/// <summary>
/// The stock of an item that can be allocated in a warehouse.
/// </summary>
/// <param name="Strategy">The picking strategy that applies: "fifo", "lifo" or "fefo".</param>
/// <param name="Quants">The quants that can be allocated, in picking order.</param>
public sealed record AvailabilityDto(string Strategy, IReadOnlyList<AvailableQuantDto> Quants);
