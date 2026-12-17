// <copyright file="AffectedBomInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>An affected bill as sent.</summary>
public sealed record AffectedBomInput
{
    /// <summary>Gets the bill.</summary>
    public Optional<Guid?> BomId { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> Note { get; init; }
}
