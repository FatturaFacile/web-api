// <copyright file="ShelfLifeViolationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// One rule a pick breaks: the minimum residual shelf life ("shelf_life") or the first-expired-first-out sequence ("fefo_sequence").
/// </summary>
/// <param name="Type">The kind of rule.</param>
/// <param name="Severity">"hard_block" or "warn_with_override".</param>
/// <param name="FailedOn">"days" or "percent" for a shelf-life violation.</param>
/// <param name="RemainingDays">The days of shelf life the lot has left.</param>
/// <param name="ResidualPercent">The share of the shelf life the lot has left.</param>
/// <param name="RequiredDays">The days of shelf life the requirement asks for.</param>
/// <param name="RequiredPercent">The share of the shelf life the requirement asks for.</param>
/// <param name="RecommendedLotId">The lot the first-expired-first-out sequence recommends, for a sequence violation.</param>
/// <param name="RecommendedExpiry">The date that governs the recommended lot.</param>
/// <param name="SelectedExpiry">The date that governs the lot that was picked.</param>
public sealed record ShelfLifeViolationDto(
    string Type,
    string Severity,
    string? FailedOn,
    int? RemainingDays,
    decimal? ResidualPercent,
    int? RequiredDays,
    decimal? RequiredPercent,
    Guid? RecommendedLotId,
    DateOnly? RecommendedExpiry,
    DateOnly? SelectedExpiry);
