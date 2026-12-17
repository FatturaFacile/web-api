// <copyright file="MrpPeggingTreeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MrpPlanning;

namespace FatturaFacile.Application.MrpPlanning.Proposals;

/// <summary>The pegging of a proposal.</summary>
public sealed record MrpPeggingTreeDto
{
    /// <summary>Gets the proposal.</summary>
    public MrpPeggingProposalDto Proposal { get; init; } = new();

    /// <summary>Gets the demand it covers.</summary>
    public IReadOnlyList<MrpPeggingDemandDto> Upstream { get; init; } = [];

    /// <summary>Gets the proposals it raises.</summary>
    public IReadOnlyList<MrpPeggingProposalDto> Downstream { get; init; } = [];

    /// <summary>Gets the independent demand at the top.</summary>
    public IReadOnlyList<MrpPeg> RootDemands { get; init; } = [];
}
