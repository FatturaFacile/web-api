// <copyright file="SyncEcommerceChannelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Runs a synchronisation now: "products" publishes the catalogue, "orders" imports new orders and "stock" aligns the
/// stock. Orders and stock respect the switches of the channel.
/// </summary>
/// <param name="Id">The channel.</param>
public sealed record SyncEcommerceChannelCommand(Guid Id) : ICommand<IReadOnlyDictionary<string, object?>>
{
    /// <summary>The synchronisation of the orders.</summary>
    public const string Orders = "orders";

    /// <summary>The synchronisation of the stock.</summary>
    public const string Stock = "stock";

    /// <summary>The publication of the catalogue.</summary>
    public const string Products = "products";

    /// <summary>Gets the accepted filters.</summary>
    public static IReadOnlyList<string> AllFilters { get; } = [Orders, Stock, Products];

    /// <summary>Gets the synchronisations to run; orders and stock when the field is not sent, none when it is null.</summary>
    public Optional<IReadOnlyList<string>?> Filters { get; init; }

    /// <summary>Gets the synchronisations to run, without duplicates.</summary>
    /// <returns>The filters.</returns>
    public IReadOnlyList<string> Effective() =>
        Filters.HasValue ? [.. (Filters.Value ?? []).Distinct(StringComparer.Ordinal)] : [Orders, Stock];
}
