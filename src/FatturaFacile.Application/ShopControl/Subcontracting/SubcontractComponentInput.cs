// <copyright file="SubcontractComponentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopControl.Subcontracting;

/// <summary>A component to send.</summary>
public sealed record SubcontractComponentInput
{
    /// <summary>Gets the production order line.</summary>
    public Optional<Guid?> LineId { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }
}
