// <copyright file="OverheadAllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>The outcome of an overhead allocation run.</summary>
public sealed record OverheadAllocationDto
{
    /// <summary>Gets the key of the run.</summary>
    public string RunKey { get; init; } = string.Empty;

    /// <summary>Gets the driver.</summary>
    public string Driver { get; init; } = string.Empty;

    /// <summary>Gets the pool.</summary>
    [FixedScaleDecimal(4)]
    public decimal PoolAmount { get; init; }

    /// <summary>Gets the amount allocated, which always equals the pool.</summary>
    [FixedScaleDecimal(4)]
    public decimal AllocatedAmount { get; init; }

    /// <summary>Gets the share of each project.</summary>
    public IReadOnlyList<OverheadShareDto> Allocations { get; init; } = [];
}
