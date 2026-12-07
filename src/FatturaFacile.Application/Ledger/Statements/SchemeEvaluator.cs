// <copyright file="SchemeEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Evaluates the rows of a statement scheme over the postings of an account range. An accounts row adds the accounts whose code starts
/// with one of its prefixes: the amount is credit less debit in an income statement scheme (revenue is positive) and debit less credit
/// in a balance sheet scheme (assets are positive), times the sign of the row. A subtotal adds the rows of its formula (each times its
/// own sign, 1 when it states none) and then applies its own sign. A heading has no amount.
/// </summary>
public static class SchemeEvaluator
{
    /// <summary>
    /// Evaluates the rows of a scheme.
    /// </summary>
    /// <param name="rows">The rows, in order.</param>
    /// <param name="movements">The postings of the range.</param>
    /// <param name="incomeStatement">Whether the scheme is an income statement scheme.</param>
    /// <returns>The rows with their amounts.</returns>
    public static IReadOnlyList<ReclassifiedRowDto> Evaluate(IReadOnlyList<StatementSchemeRow> rows, IReadOnlyList<AccountMovement> movements, bool incomeStatement)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(movements);
        var values = new Dictionary<string, decimal>(StringComparer.Ordinal);
        var result = new List<ReclassifiedRowDto>(rows.Count);
        foreach (var row in rows)
        {
            decimal? amount = row.RowType switch
            {
                StatementSchemeRules.Heading => null,
                StatementSchemeRules.Accounts => AccountsAmount(row, movements, incomeStatement),
                _ => SubtotalAmount(row, values),
            };
            if (amount is { } value)
            {
                values[row.Code] = value;
            }

            result.Add(new ReclassifiedRowDto(row.Code, row.Label, row.RowType, amount is null ? null : AccrualAmounts.Text4(amount.Value)));
        }

        return result;
    }

    private static decimal AccountsAmount(StatementSchemeRow row, IReadOnlyList<AccountMovement> movements, bool incomeStatement)
    {
        var prefixes = row.AccountPrefixes;
        var net = movements
            .Where(m => prefixes.Any(prefix => m.AccountCode.StartsWith(prefix, StringComparison.Ordinal)))
            .Sum(m => m.Net);
        return (incomeStatement ? -net : net) * row.Sign;
    }

    private static decimal SubtotalAmount(StatementSchemeRow row, Dictionary<string, decimal> values) =>
        row.Formula.Sum(operand => values.GetValueOrDefault(operand.Row) * (operand.Sign ?? 1)) * row.Sign;
}
