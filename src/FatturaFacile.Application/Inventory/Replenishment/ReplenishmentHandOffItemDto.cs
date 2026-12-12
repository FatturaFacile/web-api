// <copyright file="ReplenishmentHandOffItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// A purchase suggestion created by a replenishment hand-off.
/// </summary>
/// <param name="Id">The suggestion.</param>
/// <param name="Source">What the suggestion comes from.</param>
/// <param name="SourceId">The record the suggestion comes from, the reorder rule.</param>
/// <param name="Quantity">The quantity to buy.</param>
/// <param name="SupplierId">The supplier, if one is known.</param>
/// <param name="Status">The status of the suggestion.</param>
public sealed record ReplenishmentHandOffItemDto(Guid Id, string Source, string? SourceId, string Quantity, Guid? SupplierId, string Status);
