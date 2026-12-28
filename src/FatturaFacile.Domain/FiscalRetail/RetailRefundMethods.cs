// <copyright file="RetailRefundMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FiscalRetail;

/// <summary>How the value of returned goods goes back to the customer.</summary>
public static class RetailRefundMethods
{
    /// <summary>Cash from the drawer.</summary>
    public const string Cash = "cash";

    /// <summary>Back on the card.</summary>
    public const string Card = "card";

    /// <summary>A store credit card of the same value.</summary>
    public const string StoreCredit = "store_credit";

    /// <summary>Settled outside the till.</summary>
    public const string Other = "other";

    /// <summary>Gets every method.</summary>
    public static IReadOnlyList<string> All { get; } = [Cash, Card, StoreCredit, Other];
}
