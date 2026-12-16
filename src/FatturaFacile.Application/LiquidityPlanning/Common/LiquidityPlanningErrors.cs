// <copyright file="LiquidityPlanningErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.LiquidityPlanning.Common;

/// <summary>The business errors of the liquidity planning module.</summary>
public static class LiquidityPlanningErrors
{
    /// <summary>The manual forecast item does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ManualItemNotFound() =>
        new("liquidity_planning_manual_item_not_found", "The forecast item was not found.", parameters: null);

    /// <summary>The what-if scenario does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ScenarioNotFound() =>
        new("liquidity_planning_scenario_not_found", "The scenario was not found.", parameters: null);

    /// <summary>The alert does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException AlertNotFound() =>
        new("liquidity_planning_alert_not_found", "The alert was not found.", parameters: null);
}
