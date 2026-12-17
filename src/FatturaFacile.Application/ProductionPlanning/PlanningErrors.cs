// <copyright file="PlanningErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>The errors of manufacturing planning.</summary>
public static class PlanningErrors
{
    /// <summary>The run does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException RunNotFound() => new("mfg_mrp_run_not_found", "MRP run not found.", parameters: null);

    /// <summary>The planned order does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException PlannedOrderNotFound() => new("mfg_planned_order_not_found", "Planned order not found.", parameters: null);

    /// <summary>The forecast does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ForecastNotFound() => new("mfg_forecast_not_found", "Demand forecast not found.", parameters: null);

    /// <summary>The planned order is no longer open.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NotOpen() => new("mfg_planned_order_not_open", "status", "The planned order is no longer open.");

    /// <summary>A purchase suggestion cannot become a production order.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NotMake() => new("mfg_planned_order_not_make", "order_type", "Purchase suggestions are converted by the Procurement module.");

    /// <summary>Only open purchase suggestions can be linked to a procurement document.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NotSuggestion() => new("mfg_planned_order_not_suggestion", "status", "The planned order is not an open purchase suggestion.");
}
