// <copyright file="RetailChannelEventTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FiscalRetail;

/// <summary>The kinds of channel event.</summary>
public static class RetailChannelEventTypes
{
    /// <summary>A sale was registered at a till.</summary>
    public const string PosSaleCompleted = "pos_sale_completed";

    /// <summary>A till session was closed.</summary>
    public const string SessionClosed = "session_closed";

    /// <summary>The sellable quantity of a product changed.</summary>
    public const string StockUpdated = "stock_updated";

    /// <summary>A channel held stock for an order.</summary>
    public const string OrderPlaced = "order_placed";
}
