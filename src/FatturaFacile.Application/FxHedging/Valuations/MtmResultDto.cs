// <copyright file="MtmResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Contracts;
using FatturaFacile.Application.FxHedging.Entries;

namespace FatturaFacile.Application.FxHedging.Valuations;

/// <summary>The result of a mark-to-market valuation.</summary>
public sealed record MtmResultDto
{
    /// <summary>Gets the contract after the valuation.</summary>
    public required ContractDto Contract { get; init; }

    /// <summary>Gets the valuation.</summary>
    public required ValuationDto Valuation { get; init; }

    /// <summary>Gets the accounting entry of the change, or <see langword="null"/> when the carrying amount did not change.</summary>
    public EntryDto? Entry { get; init; }

    /// <summary>Gets the dollar-offset test.</summary>
    public required EffectivenessDto Effectiveness { get; init; }
}
