// <copyright file="CrossDockNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Allocates the number of a cross-dock order ("CD-year-0001"); a concurrent duplicate is refused by the unique index.
/// </summary>
/// <param name="orders">The orders.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class CrossDockNumbering(IRepository<CrossDockOrder> orders, IQueryExecutor executor, IDateTimeProvider clock)
{
    /// <summary>Gets the number of the next order.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The next number of the current year.</returns>
    public async Task<string> NextAsync(CancellationToken cancellationToken)
    {
        var stem = $"CD-{clock.UtcNow.Year.ToString(CultureInfo.InvariantCulture)}-";
        var last = await executor.ToListAsync(
            orders.Query().Where(o => o.Number.StartsWith(stem)).OrderByDescending(o => o.Number.Length).ThenByDescending(o => o.Number).Select(o => o.Number).Take(1),
            cancellationToken).ConfigureAwait(false);
        var sequence = last.Count == 1 && int.TryParse(last[0].AsSpan(stem.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number + 1 : 1;
        return stem + sequence.ToString("D4", CultureInfo.InvariantCulture);
    }
}
