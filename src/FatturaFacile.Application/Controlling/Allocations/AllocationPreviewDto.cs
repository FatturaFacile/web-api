// <copyright file="AllocationPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>What a run of a month would post.</summary>
public sealed record AllocationPreviewDto
{
    /// <summary>Gets the transfers, in the order of the rules.</summary>
    public IReadOnlyList<AllocationTransferDto> Transfers { get; init; } = [];

    /// <summary>Gets the rules that move nothing.</summary>
    public IReadOnlyList<SkippedRuleDto> Skipped { get; init; } = [];

    /// <summary>Gets the amount the transfers move.</summary>
    public decimal TotalAllocated { get; init; }
}
