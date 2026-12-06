// <copyright file="PriceListChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// The sales channels a price list applies to.
/// </summary>
public static class PriceListChannels
{
    /// <summary>
    /// Every channel.
    /// </summary>
    public const string Default = "DEFAULT";

    /// <summary>
    /// Business customers.
    /// </summary>
    public const string B2B = "B2B";

    /// <summary>
    /// Retail shops.
    /// </summary>
    public const string Retail = "RETAIL";

    /// <summary>
    /// Online shop.
    /// </summary>
    public const string Ecommerce = "ECOMMERCE";

    /// <summary>
    /// Gets every supported channel.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Default, B2B, Retail, Ecommerce];

    /// <summary>
    /// Determines whether a channel is supported.
    /// </summary>
    /// <param name="channel">The channel.</param>
    /// <returns><see langword="true"/> when supported.</returns>
    public static bool IsValid(string? channel) => channel is not null && All.Contains(channel, StringComparer.Ordinal);
}
