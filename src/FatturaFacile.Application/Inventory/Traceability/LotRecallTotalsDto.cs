// <copyright file="LotRecallTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// The totals of a recall dossier.
/// </summary>
/// <param name="Lots">The affected lots.</param>
/// <param name="OnHand">The quantity on hand.</param>
/// <param name="Delivered">The quantity delivered to customers.</param>
public sealed record LotRecallTotalsDto(int Lots, decimal OnHand, decimal Delivered);
