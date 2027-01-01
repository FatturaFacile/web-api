// <copyright file="CatalogParseOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Options of a file import.</summary>
public sealed class CatalogParseOptions
{
    /// <summary>Gets or sets the charset.</summary>
    public string? Charset { get; set; }

    /// <summary>Gets or sets the delimiter.</summary>
    public string? Delimiter { get; set; }

    /// <summary>Gets or sets a value indicating whether has header.</summary>
    public bool? HasHeader { get; set; }

    /// <summary>Gets or sets the price decimals.</summary>
    public int? PriceDecimals { get; set; }

    /// <summary>Gets or sets the layout.</summary>
    public IReadOnlyList<IReadOnlyList<System.Text.Json.JsonElement>>? Layout { get; set; }

    /// <summary>Gets or sets the columns.</summary>
    public IReadOnlyDictionary<string, string>? Columns { get; set; }
}
