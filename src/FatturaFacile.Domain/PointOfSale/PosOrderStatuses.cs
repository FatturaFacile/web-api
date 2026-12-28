// <copyright file="PosOrderStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PointOfSale;

/// <summary>Statuses of a till order.</summary>
public static class PosOrderStatuses
{
    /// <summary>Cart being edited.</summary>
    public const string Draft = "draft";

    /// <summary>Paid.</summary>
    public const string Paid = "paid";

    /// <summary>Paid and invoiced.</summary>
    public const string Invoiced = "invoiced";
}
