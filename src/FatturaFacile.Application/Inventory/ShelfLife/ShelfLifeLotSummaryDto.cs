// <copyright file="ShelfLifeLotSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// A lot and what is left of its shelf life, as the evaluation of a pick shows it.
/// </summary>
/// <param name="LotId">The lot.</param>
/// <param name="LotNumber">The number of the lot.</param>
/// <param name="ExpirationDate">The expiration date, if any.</param>
/// <param name="BestBeforeDate">The best-before date, if any.</param>
/// <param name="GoverningDate">The date that governs the lot, if any.</param>
/// <param name="RemainingDays">The days of shelf life left, if known.</param>
/// <param name="ResidualPercent">The share of the shelf life left, if known.</param>
/// <param name="TrafficLight">The traffic-light class, if known.</param>
public sealed record ShelfLifeLotSummaryDto(
    Guid LotId,
    string LotNumber,
    DateOnly? ExpirationDate,
    DateOnly? BestBeforeDate,
    DateOnly? GoverningDate,
    int? RemainingDays,
    decimal? ResidualPercent,
    string? TrafficLight);
