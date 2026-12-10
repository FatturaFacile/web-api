// <copyright file="MarginDocumentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Pricing;

/// <summary>
/// The sales documents the margin guardrail judges.
/// </summary>
public static class MarginDocumentTypes
{
    /// <summary>A sales quote.</summary>
    public const string SalesQuote = "sales_quote";

    /// <summary>A sales order.</summary>
    public const string SalesOrder = "sales_order";

    /// <summary>An interactive quote of the quoting module (table "cpq_quotes").</summary>
    public const string CpqQuote = "cpq_quote";

    /// <summary>Gets every document type.</summary>
    public static IReadOnlyList<string> All { get; } = [SalesQuote, SalesOrder, CpqQuote];

    /// <summary>
    /// Determines whether a document type is supported.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> when supported.</returns>
    public static bool IsValid(string? type) => type is not null && All.Contains(type, StringComparer.Ordinal);
}
