// <copyright file="SupplierReturnNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Numbers the returns to the supplier "RTV-yyyy-0001" per company and year (Laravel "ReturnsNumbering").
/// </summary>
/// <param name="returns">The supplier returns.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class SupplierReturnNumbering(IRepository<SupplierReturn> returns, ITenantCalendar calendar)
{
    /// <summary>The prefix of the number.</summary>
    public const string Prefix = "RTV";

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

    /// <summary>
    /// Gets the next number of a year.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    public Task<string> NextAsync(int year, CancellationToken cancellationToken) => NextCoreAsync(year, cancellationToken);

    private async Task<string> NextCoreAsync(int year, CancellationToken cancellationToken)
    {
        var stem = Prefix + "-" + year.ToString(CultureInfo.InvariantCulture) + "-";
        var used = await returns.ListAsync(r => r.ReturnNumber.StartsWith(stem), cancellationToken).ConfigureAwait(false);
        return ReturnsNumbering.Following(stem, used.Select(r => r.ReturnNumber));
    }
}
