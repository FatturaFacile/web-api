// <copyright file="WaveNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Waves;

/// <summary>
/// Numbers the WMS waves "WV-yyyy-0001" per company and year (Laravel "WmsNumbering").
/// </summary>
/// <param name="waves">The waves.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class WaveNumbering(IRepository<WmsWave> waves, IQueryExecutor executor, IDateTimeProvider clock)
{
    /// <summary>The prefix of a wave number.</summary>
    public const string Prefix = "WV";

    /// <summary>Gets the number of the next wave.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The next number of the current year.</returns>
    public async Task<string> NextAsync(CancellationToken cancellationToken)
    {
        var stem = $"{Prefix}-{clock.UtcNow.Year.ToString(CultureInfo.InvariantCulture)}-";
        var last = await executor.ToListAsync(
            waves.Query().Where(w => w.Number.StartsWith(stem)).OrderByDescending(w => w.Number).Select(w => w.Number).Take(1),
            cancellationToken).ConfigureAwait(false);
        var sequence = last.Count == 1 && int.TryParse(last[0].AsSpan(stem.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number + 1 : 1;
        return stem + sequence.ToString("D4", CultureInfo.InvariantCulture);
    }
}
