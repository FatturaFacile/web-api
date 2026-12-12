// <copyright file="ShelfLifeAssessment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// What is left of the shelf life of a lot on a day.
/// </summary>
/// <param name="GoverningDate">The date that governs the lot.</param>
/// <param name="RemainingDays">The days left (negative when expired), or <see langword="null"/> without a governing date.</param>
/// <param name="TotalDays">The days of the whole shelf life, when known.</param>
/// <param name="ResidualPercent">The share of the shelf life left, when the total is known.</param>
/// <param name="TrafficLight">The traffic-light class, or <see langword="null"/> without a governing date.</param>
public sealed record ShelfLifeAssessment(DateOnly? GoverningDate, int? RemainingDays, int? TotalDays, decimal? ResidualPercent, string? TrafficLight);
