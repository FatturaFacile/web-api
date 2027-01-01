// <copyright file="ConsortiumDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The consortium dto.</summary>
/// <param name="Id">The id.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="Currency">The currency.</param>
/// <param name="AllocationMethod">The allocation method.</param>
/// <param name="Status">The status.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Members">The members.</param>
/// <param name="PriceBreaks">The price breaks.</param>
/// <param name="CreatedAt">The created at.</param>
public sealed record ConsortiumDto(
    Guid Id,
    string Code,
    string Name,
    Guid? SupplierId,
    string Currency,
    string AllocationMethod,
    string Status,
    string? Notes,
    IReadOnlyList<ConsortiumMemberDto> Members,
    IReadOnlyList<PriceBreakDto> PriceBreaks,
    DateTime CreatedAt);
