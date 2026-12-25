// <copyright file="IntercompanyEliminationLedgerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The elimination and consolidation journal of a run.
/// </summary>
public sealed record IntercompanyEliminationLedgerDto
{
    /// <summary>Gets the consolidation run.</summary>
    public Guid RunId { get; init; }

    /// <summary>Gets the group currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the entries, the manual adjustments last.</summary>
    public IReadOnlyList<IntercompanyEliminationEntryDto> Entries { get; init; } = [];

    /// <summary>Gets the totals of the listed entries by elimination type.</summary>
    public IReadOnlyDictionary<string, string> TotalsByType { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);
}
