// <copyright file="InflationIndexTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The inflation indices a subscription can be indexed on.
/// </summary>
public static class InflationIndexTypes
{
    /// <summary>The Italian ISTAT FOI index.</summary>
    public const string IstatFoi = "istat_foi";

    /// <summary>The Swiss consumer price index (LIK).</summary>
    public const string Lik = "lik";

    /// <summary>Gets the accepted index types.</summary>
    public static IReadOnlyList<string> All { get; } = [IstatFoi, Lik];
}
