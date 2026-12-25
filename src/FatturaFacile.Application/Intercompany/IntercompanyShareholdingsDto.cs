// <copyright file="IntercompanyShareholdingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The schedule of shareholdings and scope of consolidation of a run.
/// </summary>
public sealed record IntercompanyShareholdingsDto
{
    /// <summary>Gets the run.</summary>
    public Guid RunId { get; init; }

    /// <summary>Gets the group currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the entities.</summary>
    public IReadOnlyList<IntercompanyShareholdingRowDto> Rows { get; init; } = [];
}
