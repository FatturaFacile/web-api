// <copyright file="OverviewFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>
/// The parameters of the overview, the report and the exports (Laravel "OverviewRequest"): the date, an optional saved scenario
/// and the ad-hoc what-if levers, which win over the saved scenario.
/// </summary>
public abstract record OverviewFields
{
    /// <summary>Gets the first day of the forecast; today when left out.</summary>
    public Optional<DateOnly?> AsOf { get; init; }

    /// <summary>Gets the language of the texts: "it", "de", "fr" or "en"; the language of the request when left out.</summary>
    public Optional<string?> Locale { get; init; }

    /// <summary>Gets the saved scenario the levers start from.</summary>
    public Optional<Guid?> ScenarioId { get; init; }

    /// <summary>Gets the ad-hoc levers.</summary>
    public Optional<LeversInput?> Levers { get; init; }
}
