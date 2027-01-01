// <copyright file="VendorRatingDashboardFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The query string of the vendor rating dashboard.</summary>
public sealed class VendorRatingDashboardFilter
{
    /// <summary>Gets a name or code fragment.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; init; }

    /// <summary>Gets the tier: A, B, C, BLOCKED or UNRATED.</summary>
    [FromQuery(Name = "tier")]
    public string? Tier { get; init; }

    /// <summary>Gets the lowest score.</summary>
    [FromQuery(Name = "min_score")]
    public string? MinScore { get; init; }

    /// <summary>Gets the highest score.</summary>
    [FromQuery(Name = "max_score")]
    public string? MaxScore { get; init; }

    /// <summary>Gets the sort field: score, name, tier, delta or computed_at.</summary>
    [FromQuery(Name = "sort")]
    public string? Sort { get; init; }

    /// <summary>Gets the direction: asc or desc.</summary>
    [FromQuery(Name = "direction")]
    public string? Direction { get; init; }

    /// <summary>Gets the page.</summary>
    [FromQuery(Name = "page")]
    public int? Page { get; init; }

    /// <summary>Gets the page size.</summary>
    [FromQuery(Name = "per_page")]
    public int? PerPage { get; init; }
}
