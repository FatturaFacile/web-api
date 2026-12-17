// <copyright file="NcrVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Quality;

/// <summary>The words of the non-conformity reports of quality inspection, a view over the non-conformities.</summary>
public static class NcrVocabulary
{
    /// <summary>No disposition yet.</summary>
    public const string PendingDisposition = "pending";

    /// <summary>The goods are used as they are.</summary>
    public const string UseAsIs = "use_as_is";

    /// <summary>The goods are reworked.</summary>
    public const string Rework = "rework";

    /// <summary>The goods are scrapped.</summary>
    public const string Scrap = "scrap";

    /// <summary>The goods go back to the supplier.</summary>
    public const string ReturnToVendor = "return_to_vendor";

    /// <summary>The NCR waits for a disposition.</summary>
    public const string Open = "open";

    /// <summary>The disposition is decided.</summary>
    public const string Dispositioned = "dispositioned";

    /// <summary>The goods of a supplier are defective.</summary>
    public const string SupplierDefect = "supplier_defect";

    /// <summary>The defect was found in house.</summary>
    public const string InternalProduction = "internal_production";

    /// <summary>A customer complained.</summary>
    public const string CustomerComplaint = "customer_complaint";

    /// <summary>The source of a non-conformity of a supplier.</summary>
    public const string SupplierSource = "supplier";

    private const string InternalSource = "internal";

    /// <summary>Gets the dispositions that can be decided.</summary>
    public static IReadOnlyList<string> Dispositions { get; } = [UseAsIs, Rework, Scrap, ReturnToVendor];

    /// <summary>Gets the source types of an NCR.</summary>
    public static IReadOnlyList<string> SourceTypes { get; } = [SupplierDefect, InternalProduction, CustomerComplaint];

    /// <summary>Gets the source of a non-conformity raised with a source type.</summary>
    /// <param name="sourceType">The source type.</param>
    /// <returns>The source.</returns>
    public static string SourceOf(string sourceType) => sourceType switch
    {
        SupplierDefect => SupplierSource,
        CustomerComplaint => CustomerComplaint,
        _ => InternalSource,
    };

    /// <summary>Gets the source type shown for a source.</summary>
    /// <param name="source">The source.</param>
    /// <returns>The source type.</returns>
    public static string SourceTypeOf(string source) => source switch
    {
        SupplierSource => SupplierDefect,
        CustomerComplaint => CustomerComplaint,
        _ => InternalProduction,
    };

    /// <summary>Gets the status of the NCR view of a non-conformity.</summary>
    /// <param name="status">The status of the non-conformity.</param>
    /// <param name="disposition">The disposition.</param>
    /// <returns>Open, dispositioned, closed or cancelled.</returns>
    public static string StatusOf(string status, string disposition)
    {
        var ended = string.Equals(status, QualityVocabulary.Closed, StringComparison.Ordinal) || string.Equals(status, QualityVocabulary.Cancelled, StringComparison.Ordinal);
        var waiting = string.Equals(disposition, PendingDisposition, StringComparison.Ordinal) ? Open : Dispositioned;
        return ended ? status : waiting;
    }
}
