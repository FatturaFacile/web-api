// <copyright file="CashFlowSectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// A section of the cash flow statement: operating, investing or financing activities.
/// </summary>
/// <param name="Lines">The lines.</param>
/// <param name="Total">The total effect on cash with four decimals.</param>
public sealed record CashFlowSectionDto(IReadOnlyList<CashFlowLineDto> Lines, string Total);
