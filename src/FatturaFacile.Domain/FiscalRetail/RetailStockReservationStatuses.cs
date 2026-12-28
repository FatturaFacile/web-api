// <copyright file="RetailStockReservationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FiscalRetail;

/// <summary>The statuses of a stock hold.</summary>
public static class RetailStockReservationStatuses
{
    /// <summary>The stock is held.</summary>
    public const string Active = "active";

    /// <summary>The order became a sale.</summary>
    public const string Committed = "committed";

    /// <summary>The order was dropped.</summary>
    public const string Released = "released";

    /// <summary>The hold ran out before it was committed or released.</summary>
    public const string Expired = "expired";
}
