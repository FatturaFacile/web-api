// <copyright file="GradingNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Grading;

/// <summary>
/// Numbers the grading inspections "GRD-yyyy-0001" per company and year (Laravel "ReturnsNumbering").
/// </summary>
/// <param name="inspections">The grading inspections.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class GradingNumbering(IRepository<ReturnGradingInspection> inspections, ITenantCalendar calendar)
{
    /// <summary>The prefix of the number.</summary>
    public const string Prefix = "GRD";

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
        var used = await inspections.ListAsync(i => i.InspectionNumber.StartsWith(stem), cancellationToken).ConfigureAwait(false);
        return ReturnsNumbering.Following(stem, used.Select(i => i.InspectionNumber));
    }
}
