// <copyright file="AdvanceReplacementNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// Numbers the advance replacements "XSHP-yyyy-0001" per company and year (Laravel "ReturnsNumbering").
/// </summary>
/// <param name="replacements">The advance replacements.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class AdvanceReplacementNumbering(IRepository<AdvanceReplacement> replacements, ITenantCalendar calendar)
{
    /// <summary>The prefix of the number.</summary>
    public const string Prefix = "XSHP";

    /// <summary>
    /// Gets the next number of the current year of the company.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    public async Task<string> NextAsync(CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await NextCoreAsync(today.Year, cancellationToken).ConfigureAwait(false);
    }

    private async Task<string> NextCoreAsync(int year, CancellationToken cancellationToken)
    {
        var stem = Prefix + "-" + year.ToString(CultureInfo.InvariantCulture) + "-";
        var used = await replacements.ListAsync(r => r.ReplacementNumber.StartsWith(stem), cancellationToken).ConfigureAwait(false);
        return ReturnsNumbering.Following(stem, used.Select(r => r.ReplacementNumber));
    }
}
