// <copyright file="GradingDispositions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// What is done with a graded unit (Laravel "ReturnGradingInspection::Dispositions").
/// </summary>
public static class GradingDispositions
{
    /// <summary>Back to the primary stock.</summary>
    public const string RestockPrimary = "restock_primary";

    /// <summary>Converted into a B-stock or refurbished item.</summary>
    public const string ConvertBStock = "convert_b_stock";

    /// <summary>Sent back to the supplier.</summary>
    public const string ReturnToSupplier = "return_to_supplier";

    /// <summary>Scrapped.</summary>
    public const string Scrap = "scrap";

    /// <summary>Gets every disposition.</summary>
    public static IReadOnlyList<string> All { get; } = [RestockPrimary, ConvertBStock, ReturnToSupplier, Scrap];
}
