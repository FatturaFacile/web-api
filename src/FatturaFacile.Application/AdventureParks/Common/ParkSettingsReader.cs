// <copyright file="ParkSettingsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AdventureParks.Common;

/// <summary>
/// Reads the operating parameters of the park of the active company: its own row of the park configurations where it has one,
/// the defaults otherwise.
/// </summary>
/// <param name="configs">The park configurations.</param>
public sealed class ParkSettingsReader(IRepository<ParkConfig> configs)
{
    /// <summary>Gets the parameters.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parameters.</returns>
    public async Task<ParkSettings> GetAsync(CancellationToken cancellationToken)
    {
        var rows = await configs.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var row = rows.OrderBy(c => c.CreatedAt).ThenBy(c => c.Id).FirstOrDefault();
        return row is null ? Defaults() : FromRow(row);
    }

    private static ParkSettings Defaults() =>
        new(
            AdventureParksDefaults.BufferMinutes,
            AdventureParksDefaults.TeacherFreeRatio,
            AdventureParksDefaults.TeacherFreePerDisabled,
            AdventureParksDefaults.PicnicCapacity,
            AdventureParksDefaults.WaiverVersionId,
            AdventureParksDefaults.WristbandPalette);

    private static ParkSettings FromRow(ParkConfig row) =>
        new(
            row.BufferMinutes,
            Math.Max(1, row.TeacherFreeRatio),
            row.TeacherFreePerDisabled,
            row.PicnicCapacity,
            row.WaiverVersionId,
            row.WristbandPalette is { Count: > 0 } palette ? palette : AdventureParksDefaults.WristbandPalette);
}
