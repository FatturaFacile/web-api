// <copyright file="CreateGelatoOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArtisanalGelato.Orders;

/// <summary>
/// Creates a new gelato pre-order (assorted praline box, custom gelato cake or take-away tub).
/// </summary>
public sealed record CreateGelatoOrderCommand : ICommand<GelatoOrderDto>
{
    /// <summary>Gets or initializes the order kind.</summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>Gets or initializes the customer name.</summary>
    public Optional<string?> CustomerName { get; init; }

    /// <summary>Gets or initializes the optional customer phone number.</summary>
    public Optional<string?> CustomerPhone { get; init; }

    /// <summary>Gets or initializes the order components.</summary>
    public Optional<IReadOnlyList<GelatoOrderComponentDto>?> Components { get; init; }

    /// <summary>Gets or initializes the total selling price.</summary>
    public Optional<decimal?> TotalPrice { get; init; }

    /// <summary>Gets or initializes the optional scheduled pickup timestamp.</summary>
    public Optional<DateTime?> PickupAt { get; init; }

    /// <summary>Gets or initializes optional notes.</summary>
    public Optional<string?> Notes { get; init; }
}
