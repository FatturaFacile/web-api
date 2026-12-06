// <copyright file="ConversionTargets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The documents the lines of an approved requisition can be converted into (Laravel "in:rfq,po").
/// </summary>
public static class ConversionTargets
{
    /// <summary>The draft request for quotation.</summary>
    public const string Rfq = "rfq";

    /// <summary>The draft purchase order.</summary>
    public const string PurchaseOrder = "po";

    /// <summary>
    /// Determines whether a value is a known target (case-sensitive, as Laravel "in").
    /// </summary>
    /// <param name="value">The target type.</param>
    /// <returns><see langword="true"/> for "rfq" and "po".</returns>
    public static bool IsKnown(string? value) =>
        string.Equals(value, Rfq, StringComparison.Ordinal) || string.Equals(value, PurchaseOrder, StringComparison.Ordinal);
}
