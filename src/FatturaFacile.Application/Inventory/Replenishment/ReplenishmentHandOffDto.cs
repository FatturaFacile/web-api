// <copyright file="ReplenishmentHandOffDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// The purchase suggestions a hand-off created (Laravel "ReplenishmentController::handOff").
/// </summary>
/// <param name="Created">How many suggestions were created.</param>
/// <param name="Data">The suggestions.</param>
public sealed record ReplenishmentHandOffDto(int Created, IReadOnlyList<ReplenishmentHandOffItemDto> Data);
