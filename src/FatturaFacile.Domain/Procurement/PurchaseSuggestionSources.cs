// <copyright file="PurchaseSuggestionSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The demand sources a purchase suggestion can come from.
/// </summary>
public static class PurchaseSuggestionSources
{
    /// <summary>
    /// A stock item that fell to its reorder point.
    /// </summary>
    public const string ReorderRule = "reorder_rule";

    /// <summary>
    /// A planned buy order of the material requirements planning.
    /// </summary>
    public const string Mrp = "mrp";

    /// <summary>
    /// An open sales order line that has to be bought.
    /// </summary>
    public const string SalesOrderLine = "sales_order_line";
}
