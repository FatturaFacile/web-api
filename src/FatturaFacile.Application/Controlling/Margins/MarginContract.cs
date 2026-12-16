// <copyright file="MarginContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>The closed lists of values of the margin reports.</summary>
public static class MarginContract
{
    /// <summary>The geography dimension, which drills from country to region to province.</summary>
    public const string Geography = "geography";

    /// <summary>The margin tier before commissions and logistics.</summary>
    public const string GrossTier = "gross";

    /// <summary>The margin tier after commissions and logistics.</summary>
    public const string CommercialTier = "commercial";

    /// <summary>The margin tier after the allocated overheads.</summary>
    public const string FullTier = "full_industrial";

    /// <summary>No comparison.</summary>
    public const string NoComparison = "none";

    /// <summary>The comparison with the period of the same length that ends the day before.</summary>
    public const string PriorPeriod = "prior_period";

    /// <summary>The comparison with the same dates a year earlier.</summary>
    public const string PriorYear = "prior_year";

    /// <summary>The comparison with the active budget of the year.</summary>
    public const string ActiveBudget = "active_budget";

    /// <summary>The comparison with the active rolling forecast of the year.</summary>
    public const string RollingForecast = "rolling_forecast";

    /// <summary>The dimensions of the reports.</summary>
    public static readonly IReadOnlyList<string> Dimensions = ["product", "product_family", "customer", Geography, "agent", "production_department", "cost_center", "job"];

    /// <summary>The margin tiers.</summary>
    public static readonly IReadOnlyList<string> Tiers = [GrossTier, CommercialTier, FullTier];

    /// <summary>The comparison modes.</summary>
    public static readonly IReadOnlyList<string> CompareModes = [NoComparison, PriorPeriod, PriorYear, ActiveBudget, RollingForecast];

    /// <summary>The measures of the cross-tab.</summary>
    public static readonly IReadOnlyList<string> Measures = ["net_revenue", "gross_margin", "commercial_margin", "full_industrial_margin", "margin_percent"];

    /// <summary>The filters of the query string, named as the columns of the facts.</summary>
    public static readonly IReadOnlyList<string> Filters =
    [
        "product_id", "product_family_id", "customer_id", "country_code", "region_code", "province_code", "sales_agent_id",
        "production_department_id", "cost_center_id", "job_id",
    ];

    /// <summary>The fact columns of the three levels of the geography.</summary>
    public static readonly IReadOnlyList<string> GeographyLevels = ["country_code", "region_code", "province_code"];

    /// <summary>Gives the fact column of a dimension.</summary>
    /// <param name="dimension">The dimension.</param>
    /// <param name="geographyDepth">The level of the geography already drilled.</param>
    /// <returns>The column.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The dimension is unknown.</exception>
    public static string Column(string dimension, int geographyDepth) => dimension switch
    {
        "product" => "product_id",
        "product_family" => "product_family_id",
        "customer" => "customer_id",
        Geography => GeographyLevels[Math.Min(geographyDepth, 2)],
        "agent" => "sales_agent_id",
        "production_department" => "production_department_id",
        "cost_center" => "cost_center_id",
        "job" => "job_id",
        _ => throw new ArgumentOutOfRangeException(nameof(dimension), dimension, "Unknown dimension."),
    };
}
