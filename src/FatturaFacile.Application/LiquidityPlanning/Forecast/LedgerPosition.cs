// <copyright file="LedgerPosition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The ledger figures the crisis indicators need.</summary>
/// <param name="NetEquity">The equity accounts plus the result of the year to date.</param>
/// <param name="FinancialDebt">The non-current liabilities.</param>
/// <param name="Ebitda">The EBITDA of the last twelve months.</param>
public sealed record LedgerPosition(decimal NetEquity, decimal FinancialDebt, decimal Ebitda);
