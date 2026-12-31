// <copyright file="BalanceSheetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The consolidated balance sheet.</summary>
/// <param name="Rows">The rows.</param>
/// <param name="TotalAssets">The assets.</param>
/// <param name="TotalLiabilitiesEquity">The liabilities and the equity.</param>
/// <param name="IsBalanced">Whether the two are equal.</param>
public sealed record BalanceSheetDto(IReadOnlyList<StatementRowDto> Rows, string TotalAssets, string TotalLiabilitiesEquity, bool IsBalanced);
