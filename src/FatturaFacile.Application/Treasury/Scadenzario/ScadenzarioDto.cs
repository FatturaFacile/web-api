// <copyright file="ScadenzarioDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Scadenzario;

/// <summary>What falls due in a period.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Entries">The entries, by date and source.</param>
/// <param name="Summary">The totals by currency.</param>
/// <param name="Truncated">Whether entries were left out.</param>
public sealed record ScadenzarioDto(
    DateOnly From,
    DateOnly To,
    IReadOnlyList<ScadenzarioEntryDto> Entries,
    IReadOnlyDictionary<string, ScadenzarioTotalDto> Summary,
    bool Truncated);
