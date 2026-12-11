// <copyright file="ToleranceDecisions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.GoodsReceiving;

/// <summary>
/// The decision of a buyer on an out-of-tolerance delivery.
/// </summary>
public static class ToleranceDecisions
{
    /// <summary>The buyer authorised the delivery.</summary>
    public const string Approved = "approved";

    /// <summary>The buyer refused the delivery.</summary>
    public const string Rejected = "rejected";
}
