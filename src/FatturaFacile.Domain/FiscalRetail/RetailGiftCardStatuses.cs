// <copyright file="RetailGiftCardStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FiscalRetail;

/// <summary>The states of a prepaid card.</summary>
public static class RetailGiftCardStatuses
{
    /// <summary>Can be spent.</summary>
    public const string Active = "active";

    /// <summary>Spent in full.</summary>
    public const string Redeemed = "redeemed";

    /// <summary>Cancelled.</summary>
    public const string Cancelled = "cancelled";
}
