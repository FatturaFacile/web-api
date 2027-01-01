// <copyright file="GetCrmForecastDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Builds the forecast dashboard.</summary>
public sealed record GetCrmForecastDashboardQuery : IQuery<CrmForecastDashboardDto>
{
    /// <summary>Gets "month" (default) or "quarter".</summary>
    public string? Granularity { get; init; }

    /// <summary>Gets the year, the current one by default.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the quarter.</summary>
    public int? Quarter { get; init; }

    /// <summary>Gets the month.</summary>
    public int? Month { get; init; }

    /// <summary>Gets the pipeline.</summary>
    public Guid? PipelineId { get; init; }

    /// <summary>Gets the representative.</summary>
    public Guid? OwnerUserId { get; init; }
}
