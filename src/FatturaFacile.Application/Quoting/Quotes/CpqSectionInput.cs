// <copyright file="CpqSectionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// A section sent with a quote draft ("sections.*").
/// </summary>
public sealed record CpqSectionInput
{
    /// <summary>Gets the identifier of the section the row replaces, which keeps its lineage.</summary>
    public Optional<Guid?> Id { get; init; }

    /// <summary>Gets the key the lines refer to the section by (required).</summary>
    public Optional<string?> Key { get; init; }

    /// <summary>Gets the title (required).</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets a value indicating whether the section starts a new page.</summary>
    public Optional<bool?> PageBreakBefore { get; init; }

    /// <summary>Gets the discount of the section in percent.</summary>
    public Optional<decimal?> DiscountPercent { get; init; }
}
