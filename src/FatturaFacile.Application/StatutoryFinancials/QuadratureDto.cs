// <copyright file="QuadratureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The rounding differences.</summary>
public sealed record QuadratureDto
{
    /// <summary>Gets the decimals kept.</summary>
    public int Scale { get; init; }

    /// <summary>Gets the rounding reserve.</summary>
    public string RoundingReserve { get; init; } = "0.0000";

    /// <summary>Gets the rounding income.</summary>
    public string RoundingIncome { get; init; } = "0.0000";

    /// <summary>Gets the rounding cost.</summary>
    public string RoundingCost { get; init; } = "0.0000";

    /// <summary>Gets the balance sheet difference.</summary>
    public string BalanceSheetResidual { get; init; } = "0.0000";

    /// <summary>Gets the income statement difference.</summary>
    public string IncomeStatementResidual { get; init; } = "0.0000";

    /// <summary>Gets the line of the rounding reserve.</summary>
    public string ReserveLineCode { get; init; } = string.Empty;

    /// <summary>Gets the line of the rounding income.</summary>
    public string IncomeLineCode { get; init; } = string.Empty;

    /// <summary>Gets the line of the rounding cost.</summary>
    public string CostLineCode { get; init; } = string.Empty;
}
