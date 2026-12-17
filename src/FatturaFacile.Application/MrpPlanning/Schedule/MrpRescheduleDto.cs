// <copyright file="MrpRescheduleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MrpPlanning.Common;

namespace FatturaFacile.Application.MrpPlanning.Schedule;

/// <summary>The result of moving a block.</summary>
public sealed record MrpRescheduleDto
{
    /// <summary>Gets the block.</summary>
    public MrpBlockDto Block { get; init; } = new();

    /// <summary>Gets the proposal.</summary>
    public MrpProposalDto Proposal { get; init; } = new();

    /// <summary>Gets the capacity.</summary>
    public MrpCapacityResultDto Capacity { get; init; } = new();
}
