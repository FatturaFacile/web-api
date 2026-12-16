// <copyright file="SettlementResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Allocations;
using FatturaFacile.Application.FxHedging.Contracts;
using FatturaFacile.Application.FxHedging.Entries;

namespace FatturaFacile.Application.FxHedging.Settlement;

/// <summary>The result of a settlement.</summary>
public sealed record SettlementResultDto
{
    /// <summary>Gets the contract after the settlement.</summary>
    public required ContractDto Contract { get; init; }

    /// <summary>Gets the allocation after the settlement, or <see langword="null"/> for a direct settlement.</summary>
    public AllocationDto? Allocation { get; init; }

    /// <summary>Gets the figures.</summary>
    public required SettlementFiguresDto Result { get; init; }

    /// <summary>Gets the entries: the settlement and the release of the hedge reserve.</summary>
    public IReadOnlyList<EntryDto> Entries { get; init; } = [];
}
