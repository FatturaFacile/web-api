// <copyright file="InventoryCountRecordedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// The outcome of a recorded count. It is blind-safe: nothing reveals the system quantity or the variance.
/// </summary>
/// <param name="RecountRequired">Whether the line goes back for a recount.</param>
/// <param name="RecountRound">The recount round of the line.</param>
public sealed record InventoryCountRecordedDto(bool RecountRequired, int RecountRound);
