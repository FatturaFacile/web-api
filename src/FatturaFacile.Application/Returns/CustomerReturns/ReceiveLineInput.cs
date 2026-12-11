// <copyright file="ReceiveLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// The quantity that arrived of a line of a customer return.
/// </summary>
public sealed record ReceiveLineInput
{
    /// <summary>Gets the line (required).</summary>
    public Optional<Guid?> Id { get; init; }

    /// <summary>Gets the quantity that arrived (required, not negative, at most the quantity asked).</summary>
    public Optional<decimal?> QuantityReceived { get; init; }
}
