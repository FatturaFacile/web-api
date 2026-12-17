// <copyright file="CostingReportLabels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>The columns and titles of the exports, with their English texts.</summary>
public static class CostingReportLabels
{
    /// <summary>The columns of the variance export.</summary>
    public static readonly IReadOnlyList<string> VarianceColumns =
    [
        "order_number", "settled_on", "department_code", "standard_cost_for_output", "actual_cost", "material_usage_variance", "material_price_variance", "scrap_yield_variance", "labor_efficiency_variance", "labor_rate_variance", "machine_efficiency_variance", "machine_rate_variance", "subcontracting_variance", "overhead_absorption_variance", "total_variance",
    ];

    /// <summary>The columns of the WIP export.</summary>
    public static readonly IReadOnlyList<string> WipColumns =
    [
        "order_number", "item_code", "item_name", "department_code", "status", "direct_production_cost", "absorbed_industrial_overhead",
        "excluded_non_production_cost", "production_cost", "write_down", "valuation", "wip_balance",
    ];

    /// <summary>The titles of the exports.</summary>
    public static readonly IReadOnlyList<string> Titles = ["title_variance", "title_wip_italian_oic13_tuir", "title_wip_swiss_co_fer17"];
}
