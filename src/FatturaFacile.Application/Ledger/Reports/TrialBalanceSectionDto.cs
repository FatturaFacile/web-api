// <copyright file="TrialBalanceSectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// The trial balance of one range of dates: the rows and their totals. The comparison range of a report is one too.
/// </summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Rows">The accounts that have a movement or a balance, by account code.</param>
/// <param name="Totals">The totals.</param>
public sealed record TrialBalanceSectionDto(string From, string To, IReadOnlyList<TrialBalanceRowDto> Rows, TrialBalanceTotalsDto Totals);
