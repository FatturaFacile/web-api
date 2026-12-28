// <copyright file="RetailDrawerSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The cash of a drawer.</summary>
/// <param name="OpeningFloat">The float.</param>
/// <param name="CashSales">The cash of the sales.</param>
/// <param name="PayIn">The money put in.</param>
/// <param name="PayOut">The money taken out.</param>
/// <param name="SafeDrop">The money moved to the safe.</param>
/// <param name="CashRefunds">The cash handed back for returns.</param>
/// <param name="ExpectedCash">What should be in the drawer; hidden while it is being counted.</param>
public sealed record RetailDrawerSummaryDto(
    decimal OpeningFloat,
    decimal CashSales,
    decimal PayIn,
    decimal PayOut,
    decimal SafeDrop,
    decimal CashRefunds,
    decimal? ExpectedCash);
