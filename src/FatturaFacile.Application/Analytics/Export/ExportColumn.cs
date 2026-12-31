// <copyright file="ExportColumn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Export;

/// <summary>A column of an exported table.</summary>
/// <param name="Key">The key in the rows.</param>
/// <param name="Label">The header.</param>
/// <param name="Kind">"dimension", "measure" or "comparison".</param>
/// <param name="Type">The type of a dimension.</param>
/// <param name="Unit">The unit of a value.</param>
/// <param name="Additive">Whether the values can be added up.</param>
public sealed record ExportColumn(string Key, string Label, string Kind, string? Type = null, string? Unit = null, bool Additive = false)
{
    /// <summary>Gets a value indicating whether the column holds numbers.</summary>
    public bool IsNumber => !string.Equals(Kind, "dimension", StringComparison.Ordinal);
}
