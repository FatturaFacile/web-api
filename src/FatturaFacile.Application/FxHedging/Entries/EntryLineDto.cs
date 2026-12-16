// <copyright file="EntryLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Entries;

/// <summary>One line of a generated accounting entry.</summary>
public sealed record EntryLineDto
{
    /// <summary>Gets the posting role.</summary>
    public string Role { get; init; } = string.Empty;

    /// <summary>Gets the debit amount.</summary>
    public decimal Debit { get; init; }

    /// <summary>Gets the credit amount.</summary>
    public decimal Credit { get; init; }

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;
}
