// <copyright file="AllocationResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The result of an allocation request: the new allocations and the recomputed items.
/// </summary>
/// <param name="Allocations">The new allocations.</param>
/// <param name="Items">The recomputed items.</param>
public sealed record AllocationResultDto(
    IReadOnlyList<ReceivableAllocationDto> Allocations,
    IReadOnlyList<ReceivableItemDto> Items);
