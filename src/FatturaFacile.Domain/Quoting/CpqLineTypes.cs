// <copyright file="CpqLineTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Quoting;

/// <summary>
/// The kinds of line of an interactive quote (Laravel "QuoteLineType").
/// </summary>
public static class CpqLineTypes
{
    /// <summary>A product.</summary>
    public const string Product = "product";

    /// <summary>A fixed-price service.</summary>
    public const string ServiceFixed = "service_fixed";

    /// <summary>A time and material service.</summary>
    public const string ServiceTimeAndMaterial = "service_time_and_material";

    /// <summary>A text note without price.</summary>
    public const string TextNote = "text_note";

    /// <summary>A running subtotal of a section.</summary>
    public const string Subtotal = "subtotal";

    /// <summary>Gets every line type.</summary>
    public static IReadOnlyList<string> All { get; } = [Product, ServiceFixed, ServiceTimeAndMaterial, TextNote, Subtotal];

    /// <summary>
    /// Determines whether a line type is known.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> when known.</returns>
    public static bool IsValid(string? type) => type is not null && All.Contains(type, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether a line of the type carries a price.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> when priced.</returns>
    public static bool IsPriced(string type) =>
        !string.Equals(type, TextNote, StringComparison.Ordinal) && !string.Equals(type, Subtotal, StringComparison.Ordinal);

    /// <summary>
    /// Determines whether a line of the type is billed when the quote is converted.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> when billable.</returns>
    public static bool IsBillable(string type) =>
        string.Equals(type, Product, StringComparison.Ordinal) || string.Equals(type, ServiceFixed, StringComparison.Ordinal) || string.Equals(type, ServiceTimeAndMaterial, StringComparison.Ordinal);
}
