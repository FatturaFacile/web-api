// <copyright file="ConsolidationBalanceSheetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>The consolidated balance sheet of the movements of the period.</summary>
public sealed record ConsolidationBalanceSheetDto
{
    /// <summary>Gets the assets.</summary>
    public decimal TotalAssets { get; init; }

    /// <summary>Gets the liabilities.</summary>
    public decimal TotalLiabilities { get; init; }

    /// <summary>Gets the equity.</summary>
    public decimal TotalEquity { get; init; }

    /// <summary>Gets the result of the period.</summary>
    public decimal NetIncome { get; init; }

    /// <summary>Gets a value indicating whether assets equal liabilities, equity and result.</summary>
    public bool IsBalanced { get; init; }
}
