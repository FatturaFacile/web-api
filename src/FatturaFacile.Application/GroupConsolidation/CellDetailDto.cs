// <copyright file="CellDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The audit trail of one cell of the worksheet.</summary>
public sealed record CellDetailDto
{
    /// <summary>Gets the group account.</summary>
    public string AccountCode { get; init; } = string.Empty;

    /// <summary>Gets the column key.</summary>
    public string Column { get; init; } = string.Empty;

    /// <summary>Gets the amount.</summary>
    public string Amount { get; init; } = string.Empty;

    /// <summary>Gets the journal lines; empty for entity and aggregate columns.</summary>
    public IReadOnlyList<CellEntryDto> Entries { get; init; } = [];

    /// <summary>Gets the translation, for an entity column.</summary>
    public CellTranslationDto? Translation { get; init; }
}
