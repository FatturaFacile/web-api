// <copyright file="StatementNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Numbers the statements ("EC-2026-00001") and their commission invoices ("AF-2026-00001"): the next number of the year follows
/// the highest one used (Laravel "StatementService::nextNumber").
/// </summary>
/// <param name="statements">The statements.</param>
public sealed class StatementNumbering(IRepository<Statement> statements)
{
    /// <summary>The prefix of a statement number.</summary>
    public const string StatementPrefix = "EC";

    /// <summary>The prefix of the number of a commission invoice.</summary>
    public const string InvoicePrefix = "AF";

    private const int Digits = 5;

    /// <summary>Gets the next number of a statement.</summary>
    /// <param name="year">The year of the end of the period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    public async Task<string> NextStatementAsync(int year, CancellationToken cancellationToken)
    {
        var pattern = Pattern(StatementPrefix, year);
        var used = await statements.ListAsync(s => s.Number.StartsWith(pattern), cancellationToken).ConfigureAwait(false);
        return Next(pattern, used.Select(s => s.Number));
    }

    /// <summary>Gets the next number of a commission invoice.</summary>
    /// <param name="year">The year of the date of the invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    public async Task<string> NextInvoiceAsync(int year, CancellationToken cancellationToken)
    {
        var pattern = Pattern(InvoicePrefix, year);
        var used = await statements.ListAsync(s => s.SelfBillingNumber != null && s.SelfBillingNumber.StartsWith(pattern), cancellationToken).ConfigureAwait(false);
        return Next(pattern, used.Select(s => s.SelfBillingNumber!));
    }

    private static string Pattern(string prefix, int year) => prefix + "-" + StatementErrors.YearText(year) + "-";

    private static string Next(string pattern, IEnumerable<string> used)
    {
        var last = used.Order(StringComparer.Ordinal).LastOrDefault();
        var next = last is not null && int.TryParse(last.AsSpan(pattern.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number + 1 : 1;
        return pattern + next.ToString(CultureInfo.InvariantCulture).PadLeft(Digits, '0');
    }
}
