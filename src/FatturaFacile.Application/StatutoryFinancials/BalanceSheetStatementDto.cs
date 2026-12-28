// <copyright file="BalanceSheetStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>A generated balance sheet.</summary>
public sealed record BalanceSheetStatementDto
{
    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<StatutoryLineDto> Lines { get; init; } = [];

    /// <summary>Gets the total assets.</summary>
    public string TotalAssets { get; init; } = "0.0000";

    /// <summary>Gets the total liabilities and equity.</summary>
    public string TotalLiabilitiesEquity { get; init; } = "0.0000";
}
