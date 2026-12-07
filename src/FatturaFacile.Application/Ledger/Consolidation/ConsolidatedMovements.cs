// <copyright file="ConsolidatedMovements.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Turns the rows of a run into the movements the ledger statements are built from: one movement per account of the group chart, with
/// the contribution of every balance of every member and the lines of every adjustment on that account. The statements of a run reuse
/// the builders of the ledger reports on these movements.
/// </summary>
public static class ConsolidatedMovements
{
    /// <summary>
    /// Builds the movements of the group chart.
    /// </summary>
    /// <param name="balances">The balances of the members.</param>
    /// <param name="lines">The lines of the adjustments.</param>
    /// <returns>The accounts with a balance, by account code; the debit or the credit holds the net balance.</returns>
    public static IReadOnlyList<AccountMovement> Build(IEnumerable<ConsolidationRunBalance> balances, IEnumerable<ConsolidationAdjustmentLine> lines)
    {
        ArgumentNullException.ThrowIfNull(balances);
        ArgumentNullException.ThrowIfNull(lines);
        var rows = balances.Select(b => (Code: b.AccountCode, Name: b.AccountName, Type: b.AccountType, Net: b.Contribution))
            .Concat(lines.Select(l => (Code: l.AccountCode, Name: l.AccountName, Type: l.AccountType, l.Net)));
        return
        [
            .. rows
                .GroupBy(r => r.Code, StringComparer.Ordinal)
                .Select(g => (Code: g.Key, g.First().Name, g.First().Type, Net: ConsolidationNumbers.Amount(g.Sum(r => r.Net))))
                .Where(a => a.Net != 0m)
                .OrderBy(a => a.Code, StringComparer.Ordinal)
                .Select(a => new AccountMovement(IdOf(a.Code), a.Code, a.Name, a.Type, Math.Max(a.Net, 0m), Math.Max(-a.Net, 0m))),
        ];
    }

    /// <summary>
    /// Derives the identifier of an account of the group chart from its code: the same code always gives the same identifier.
    /// </summary>
    /// <param name="code">The account code.</param>
    /// <returns>The identifier.</returns>
    public static Guid IdOf(string code)
    {
        ArgumentNullException.ThrowIfNull(code);
        return new Guid(SHA256.HashData(Encoding.UTF8.GetBytes(code)).AsSpan(0, 16));
    }
}
