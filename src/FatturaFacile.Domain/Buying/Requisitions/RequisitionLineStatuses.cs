// <copyright file="RequisitionLineStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Buying.Requisitions;

/// <summary>
/// The item types, conversion statuses and sourcing statuses of a requisition line.
/// </summary>
public static class RequisitionLineStatuses
{
    /// <summary>The line names a catalog item.</summary>
    public const string CatalogItem = "catalog_item";

    /// <summary>The line is free text.</summary>
    public const string FreeText = "free_text";

    /// <summary>Nothing of the line was converted.</summary>
    public const string Unconverted = "unconverted";

    /// <summary>Part of the line was converted.</summary>
    public const string PartiallyConverted = "partially_converted";

    /// <summary>The whole line was converted.</summary>
    public const string FullyConverted = "fully_converted";

    /// <summary>The line is open for sourcing.</summary>
    public const string Open = "open";

    /// <summary>An RFQ quotes the line.</summary>
    public const string InQuotation = "in_quotation";

    /// <summary>The line is partly ordered.</summary>
    public const string PartiallyOrdered = "partially_ordered";

    /// <summary>The line is ordered.</summary>
    public const string Ordered = "ordered";

    /// <summary>
    /// Gets the item types a line accepts.
    /// </summary>
    public static IReadOnlyList<string> ItemTypes { get; } = [CatalogItem, FreeText];

    /// <summary>
    /// Resolves the conversion status of a line.
    /// </summary>
    /// <param name="requested">The requested quantity.</param>
    /// <param name="converted">The converted quantity.</param>
    /// <returns>The conversion status.</returns>
    public static string Conversion(decimal requested, decimal converted)
    {
        var full = converted >= requested ? FullyConverted : PartiallyConverted;
        return converted <= 0m ? Unconverted : full;
    }
}
