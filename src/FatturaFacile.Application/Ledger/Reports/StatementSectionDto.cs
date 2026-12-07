// <copyright file="StatementSectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// A section of the income statement (revenue, cost of goods sold, expenses) or of the balance sheet (assets, liabilities, equity).
/// </summary>
/// <param name="Lines">The accounts, by account code.</param>
/// <param name="Total">The total with four decimals.</param>
/// <param name="CompareTotal">The total of the comparison with four decimals; <see langword="null"/> without a comparison.</param>
public sealed record StatementSectionDto(IReadOnlyList<StatementLineDto> Lines, string Total, string? CompareTotal);
