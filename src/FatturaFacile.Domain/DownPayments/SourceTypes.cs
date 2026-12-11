// <copyright file="SourceTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// The kind of document a down-payment chain is built from.
/// </summary>
public static class SourceTypes
{
    /// <summary>A sales order.</summary>
    public const string SalesOrder = "sales_order";

    /// <summary>A sales quote.</summary>
    public const string Quote = "quote";

    /// <summary>A contract stated in the request.</summary>
    public const string Contract = "contract";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [SalesOrder, Quote, Contract];
}
