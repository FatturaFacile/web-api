// <copyright file="InvoiceMatchTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The kinds of matching of a supplier invoice (Laravel "InvoiceMatchType").
/// </summary>
public static class InvoiceMatchTypes
{
    /// <summary>
    /// Invoice against order only (service lines, subcontracting).
    /// </summary>
    public const string TwoWay = "2_way";

    /// <summary>
    /// Invoice against order and goods received.
    /// </summary>
    public const string ThreeWay = "3_way";

    /// <summary>
    /// Gets both kinds.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [TwoWay, ThreeWay];
}
