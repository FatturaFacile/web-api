// <copyright file="ListItemStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// Where an effect of a list stands.
/// </summary>
public static class ListItemStatuses
{
    /// <summary>Still with the bank.</summary>
    public const string Open = "OPEN";

    /// <summary>Collected.</summary>
    public const string Settled = "SETTLED";

    /// <summary>Came back unpaid, protested or recalled.</summary>
    public const string Returned = "RETURNED";
}
