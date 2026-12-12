// <copyright file="WmsDeliveryPriorities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The delivery priorities a picking wave rule can select (Laravel "DeliveryPriority").
/// </summary>
public static class WmsDeliveryPriorities
{
    /// <summary>Every priority.</summary>
    public const string All = "all";

    /// <summary>Express shipments.</summary>
    public const string Express = "express";

    /// <summary>Standard shipments.</summary>
    public const string Standard = "standard";

    /// <summary>Economy shipments.</summary>
    public const string Economy = "economy";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> Values { get; } = [All, Express, Standard, Economy];
}
