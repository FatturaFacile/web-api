// <copyright file="Art36ActivityLedgerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The ledger of one separate activity.</summary>
public sealed record Art36ActivityLedgerDto
{
    /// <summary>Gets the activity.</summary>
    public Guid ActivityId { get; init; }

    /// <summary>Gets the code.</summary>
    public string ActivityCode { get; init; } = string.Empty;

    /// <summary>Gets the ATECO code.</summary>
    public string? AtecoCode { get; init; }

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the regime.</summary>
    public string RegimeType { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether this is the main activity.</summary>
    public bool IsMainActivity { get; init; }

    /// <summary>Gets the figures of the period.</summary>
    public required Art36ActivityFiguresDto Settlement { get; init; }
}
