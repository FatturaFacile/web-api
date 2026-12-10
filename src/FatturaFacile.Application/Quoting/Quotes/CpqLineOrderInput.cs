// <copyright file="CpqLineOrderInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// The new place of a line in a reorder ("line_order.*").
/// </summary>
public sealed record CpqLineOrderInput
{
    /// <summary>Gets the line (required).</summary>
    public Optional<Guid?> Id { get; init; }

    /// <summary>Gets the section the line moves to, or none.</summary>
    public Optional<Guid?> SectionId { get; init; }
}
