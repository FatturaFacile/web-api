// <copyright file="CmmsSparePartFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.SpareParts;

/// <summary>The filters of the spare part list.</summary>
public sealed record CmmsSparePartFilters
{
    /// <summary>Gets the asset.</summary>
    public Guid? AssetId { get; init; }

    /// <summary>Gets whether the part is critical.</summary>
    public bool? IsCritical { get; init; }

    /// <summary>Gets the stock state.</summary>
    public string? Health { get; init; }

    /// <summary>Gets the text searched in SKU and name.</summary>
    public string? Search { get; init; }
}
