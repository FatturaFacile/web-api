// <copyright file="LedgerTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// The totals of the entries a ledger query matches (not only of the page).
/// </summary>
/// <param name="Commission">The commissions after credit notes, as text with two decimals.</param>
/// <param name="Eligible">The payable amount, as text with two decimals.</param>
/// <param name="Settled">The paid amount, as text with two decimals.</param>
/// <param name="Blocked">The commission of the collected basis that waits for a reconciled collection, as text with two decimals.</param>
public sealed record LedgerTotalsDto(string Commission, string Eligible, string Settled, string Blocked);
