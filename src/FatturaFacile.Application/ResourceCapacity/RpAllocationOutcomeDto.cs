// <copyright file="RpAllocationOutcomeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>What a booking command changed: the allocation acted on, every allocation written, the overload left and the warnings.</summary>
/// <param name="Allocation">The allocation the user acted on.</param>
/// <param name="Allocations">Every allocation written (two for a split).</param>
/// <param name="Overload">The overload left over the touched weeks.</param>
/// <param name="Warnings">The non blocking findings.</param>
public sealed record RpAllocationOutcomeDto(
    RpAllocationDto Allocation,
    IReadOnlyList<RpAllocationDto> Allocations,
    RpOverloadDto Overload,
    IReadOnlyList<RpIssueDto> Warnings);
