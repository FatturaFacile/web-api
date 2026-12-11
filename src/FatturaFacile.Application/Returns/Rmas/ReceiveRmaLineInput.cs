// <copyright file="ReceiveRmaLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// The quantity that arrived of a line of a return authorisation.
/// </summary>
public sealed record ReceiveRmaLineInput
{
    /// <summary>Gets the line of the return.</summary>
    public Optional<Guid?> Id { get; init; }

    /// <summary>Gets the quantity that arrived.</summary>
    public Optional<decimal?> QuantityReceived { get; init; }
}
