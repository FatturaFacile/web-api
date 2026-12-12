// <copyright file="GenerateSlottingRecommendationsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// Analyses the picks of a warehouse and replaces its pending recommendations with new ones ("POST
/// /api/v1/wms/slotting-recommendations/generate").
/// </summary>
public sealed record GenerateSlottingRecommendationsCommand : ICommand<SlottingGenerationDto>, ITransactionalRequest
{
    /// <summary>The days analysed when none are given.</summary>
    public const int DefaultPeriodDays = 30;

    /// <summary>The shortest period.</summary>
    public const int MinPeriodDays = 7;

    /// <summary>The longest period.</summary>
    public const int MaxPeriodDays = 365;

    /// <summary>Gets the warehouse.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the days of picks to analyse.</summary>
    public Optional<int?> PeriodDays { get; init; }
}
