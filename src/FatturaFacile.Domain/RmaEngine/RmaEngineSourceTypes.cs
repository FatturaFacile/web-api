// <copyright file="RmaEngineSourceTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.RmaEngine;

/// <summary>
/// The kinds of original sale an RMA can refer to (Laravel "ReturnSource"). The point-of-sale receipt of the Laravel engine is
/// not a source of this API: the retail POS sales are not part of the sales documents the engine can read.
/// </summary>
public static class RmaEngineSourceTypes
{
    /// <summary>An invoice.</summary>
    public const string Invoice = "invoice";

    /// <summary>A sales order.</summary>
    public const string SalesOrder = "sales_order";

    /// <summary>Gets the sources a return can be requested against.</summary>
    public static IReadOnlyList<string> All { get; } = [Invoice, SalesOrder];
}
