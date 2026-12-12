// <copyright file="PickShelfLifeEvaluation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// What is wrong with picking the lot of a pick line, if anything (the legacy "PickShelfLifeService::evaluate").
/// </summary>
/// <param name="Severity">"hard_block" when a violation refuses the pick, "warn_with_override" when a manager can confirm it, or <see langword="null"/> when the pick is in order.</param>
/// <param name="Violations">The rules the pick breaks.</param>
/// <param name="SelectedLot">The lot of the line, if it has one.</param>
/// <param name="RecommendedLot">The lot that expires earlier and should go first, if any.</param>
/// <param name="Requirement">The minimum residual shelf life that was applied.</param>
/// <param name="Context">The sale the pick is for.</param>
public sealed record PickShelfLifeEvaluation(
    string? Severity,
    IReadOnlyList<ShelfLifeViolationDto> Violations,
    ShelfLifeLotSummaryDto? SelectedLot,
    ShelfLifeLotSummaryDto? RecommendedLot,
    ShelfLifeRequirement Requirement,
    PickShelfLifeContextDto Context);
