// <copyright file="CustomFieldOrderItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CustomFields;

/// <summary>The new place of a field.</summary>
public sealed record CustomFieldOrderItem
{
    /// <summary>Gets the definition.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the order; the index of the item when absent.</summary>
    public Optional<int?> Position { get; init; }

    /// <summary>Gets the tab.</summary>
    public Optional<string?> TabKey { get; init; }

    /// <summary>Gets the section.</summary>
    public Optional<string?> SectionKey { get; init; }
}
