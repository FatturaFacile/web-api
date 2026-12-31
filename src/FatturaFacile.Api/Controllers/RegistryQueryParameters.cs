// <copyright file="RegistryQueryParameters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierMaster;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The query string of the supplier registry.</summary>
public sealed class RegistryQueryParameters
{
    /// <summary>Gets or sets the country.</summary>
    [FromQuery(Name = "country")]
    public string? Country { get; set; }

    /// <summary>Gets or sets the form status.</summary>
    [FromQuery(Name = "qualification_status")]
    public string? QualificationStatus { get; set; }

    /// <summary>Gets or sets the tier.</summary>
    [FromQuery(Name = "rating_tier")]
    public string? RatingTier { get; set; }

    /// <summary>Gets or sets the certificate state.</summary>
    [FromQuery(Name = "certification")]
    public string? Certification { get; set; }

    /// <summary>Gets or sets whether only blocked suppliers are listed (1 or true).</summary>
    [FromQuery(Name = "po_blocked")]
    public string? PoBlocked { get; set; }

    /// <summary>Gets or sets the search text.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; set; }

    /// <summary>Gets or sets the sort column.</summary>
    [FromQuery(Name = "sort")]
    public string? Sort { get; set; }

    /// <summary>Gets or sets the direction.</summary>
    [FromQuery(Name = "direction")]
    public string? Direction { get; set; }

    /// <summary>Builds the filter.</summary>
    /// <returns>The filter.</returns>
    public RegistryFilter ToFilter() => new(
        Country,
        QualificationStatus,
        RatingTier,
        Certification,
        string.Equals(PoBlocked, "1", StringComparison.Ordinal) || string.Equals(PoBlocked, "true", StringComparison.Ordinal) ? true : null,
        Search,
        Sort,
        Direction);
}
