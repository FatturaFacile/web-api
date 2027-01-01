// <copyright file="ComparisonStrategyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The totals of one buying strategy.</summary>
/// <param name="Strategy">The strategy.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="TotalNet">The total net.</param>
/// <param name="TotalList">The total list.</param>
/// <param name="TotalLanded">The total landed.</param>
/// <param name="SavingsVsList">The savings vs list.</param>
/// <param name="SavingsVsSingle">The savings vs single.</param>
/// <param name="CoveredLines">The covered lines.</param>
/// <param name="UncoveredLines">The uncovered lines.</param>
/// <param name="LongestLeadTimeDays">The longest lead time days.</param>
/// <param name="Allocations">The allocations.</param>
public sealed record ComparisonStrategyDto(
    string Strategy,
    Guid? SupplierId,
    decimal TotalNet,
    decimal TotalList,
    decimal TotalLanded,
    decimal SavingsVsList,
    decimal SavingsVsSingle,
    int CoveredLines,
    int UncoveredLines,
    int? LongestLeadTimeDays,
    IReadOnlyList<ComparisonAllocationDto> Allocations);
