// <copyright file="ExpenseReportNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Gives the expense reports of the company their numbers: ER-YYYY-NNNN, in sequence for each year.</summary>
/// <param name="reports">The expense reports.</param>
public sealed class ExpenseReportNumbering(IRepository<ExpenseReport> reports)
{
    private const string Prefix = "ER-";
    private const int Digits = 4;

    /// <summary>Finds the next number of a year.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    public async Task<string> NextAsync(int year, CancellationToken cancellationToken)
    {
        var pattern = Prefix + year.ToString("D4", CultureInfo.InvariantCulture) + "-";
        var used = await reports.ListAsync(r => r.ReportNumber.StartsWith(pattern), cancellationToken).ConfigureAwait(false);
        var last = used.Select(r => r.ReportNumber).Order(StringComparer.Ordinal).LastOrDefault();
        var next = last is not null && int.TryParse(last.AsSpan(pattern.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number + 1 : 1;
        return pattern + next.ToString(CultureInfo.InvariantCulture).PadLeft(Digits, '0');
    }
}
