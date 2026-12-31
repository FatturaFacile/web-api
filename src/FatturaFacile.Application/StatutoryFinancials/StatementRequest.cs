// <copyright file="StatementRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>What the statements are built from.</summary>
/// <param name="Standard">The accounting standard.</param>
/// <param name="Method">The requested income statement method.</param>
/// <param name="Scale">The decimals kept.</param>
/// <param name="Year">The fiscal year.</param>
/// <param name="ComparativeYear">The comparative fiscal year.</param>
/// <param name="CogsShares">The allocation to the cost of goods sold, in percent.</param>
public sealed record StatementRequest(
    string Standard,
    string Method,
    int Scale,
    FiscalYear Year,
    FiscalYear? ComparativeYear,
    IReadOnlyDictionary<string, decimal> CogsShares);
