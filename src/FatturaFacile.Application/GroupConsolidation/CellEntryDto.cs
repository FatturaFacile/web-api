// <copyright file="CellEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A journal line behind a cell.</summary>
public sealed record CellEntryDto
{
    /// <summary>Gets the journal.</summary>
    public Guid JournalId { get; init; }

    /// <summary>Gets the journal number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the phase.</summary>
    public string Phase { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the line.</summary>
    public Guid LineId { get; init; }

    /// <summary>Gets the entity.</summary>
    public Guid? NodeId { get; init; }

    /// <summary>Gets the other entity.</summary>
    public Guid? CounterpartyNodeId { get; init; }

    /// <summary>Gets the debit.</summary>
    public string Debit { get; init; } = string.Empty;

    /// <summary>Gets the credit.</summary>
    public string Credit { get; init; } = string.Empty;

    /// <summary>Gets the exchange rate.</summary>
    public string? FxRate { get; init; }

    /// <summary>Gets the calculation.</summary>
    public string? Formula { get; init; }

    /// <summary>Gets the source.</summary>
    public string? SourceRef { get; init; }

    /// <summary>Gets the lot, when the line comes from one.</summary>
    public CellSourceDto? SourceDetail { get; init; }
}
