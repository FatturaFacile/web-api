// <copyright file="UpdateGelatoOrderStatusCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArtisanalGelato.Orders;

/// <summary>
/// Advances or cancels a gelato pre-order along its lifecycle.
/// </summary>
public sealed record UpdateGelatoOrderStatusCommand : ICommand<GelatoOrderDto>
{
    /// <summary>Gets or initializes the order identifier.</summary>
    public Guid OrderId { get; init; }

    /// <summary>Gets or initializes the target status.</summary>
    public Optional<string?> Status { get; init; }
}
