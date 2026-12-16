// <copyright file="ProposalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Proposals;

/// <summary>The automatic dunning proposal.</summary>
public sealed record ProposalDto
{
    /// <summary>Gets the open items with their status.</summary>
    public IReadOnlyList<ProposalItemDto> Items { get; init; } = [];

    /// <summary>Gets the proposed items grouped into notices.</summary>
    public IReadOnlyList<ProposalGroupDto> Groups { get; init; } = [];
}
