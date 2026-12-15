// <copyright file="PickingWaveNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Numbers the picking waves "PW-yyyy-0001" per company and year.</summary>
/// <param name="waves">The waves.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class PickingWaveNumbering(IRepository<PickingWave> waves, IQueryExecutor executor, IDateTimeProvider clock)
{
    /// <summary>The prefix of a picking wave number.</summary>
    public const string Prefix = "PW";

    /// <summary>Gets the number of the next wave.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The next number of the current year.</returns>
    public async Task<string> NextAsync(CancellationToken cancellationToken)
    {
        var stem = $"{Prefix}-{clock.UtcNow.Year.ToString(CultureInfo.InvariantCulture)}-";
        var last = await executor.ToListAsync(
            waves.Query().Where(w => w.WaveNumber.StartsWith(stem)).OrderByDescending(w => w.WaveNumber).Select(w => w.WaveNumber).Take(1),
            cancellationToken).ConfigureAwait(false);
        var sequence = last.Count == 1 && int.TryParse(last[0].AsSpan(stem.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number + 1 : 1;
        return stem + sequence.ToString("D4", CultureInfo.InvariantCulture);
    }
}
