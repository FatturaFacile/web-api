// <copyright file="MrpPeggingDemandDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Proposals;

/// <summary>A demand of a pegging tree.</summary>
public sealed record MrpPeggingDemandDto
{
    /// <summary>Gets the source type.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the source.</summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the parent proposal.</summary>
    public MrpPeggingProposalDto? Proposal { get; init; }

    /// <summary>Gets the demand of the parent.</summary>
    public IReadOnlyList<MrpPeggingDemandDto> Upstream { get; init; } = [];
}
