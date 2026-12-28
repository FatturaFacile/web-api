// <copyright file="GetApiaryMapQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="GetApiaryMapQuery"/>.
/// </summary>
/// <param name="apiaries">The apiaries.</param>
/// <param name="hives">The hives.</param>
/// <param name="guard">The withdrawal guard.</param>
/// <param name="clock">The clock.</param>
public sealed class GetApiaryMapQueryHandler(
    IRepository<Apiary> apiaries,
    IRepository<Hive> hives,
    WithdrawalGuard guard,
    IDateTimeProvider clock)
    : IRequestHandler<GetApiaryMapQuery, ApiaryMapDto>
{
    /// <inheritdoc/>
    public async Task<ApiaryMapDto> Handle(GetApiaryMapQuery request, CancellationToken cancellationToken)
    {
        var rows = (await apiaries.ListAsync(a => a.IsActive, cancellationToken).ConfigureAwait(false))
            .OrderBy(a => a.Code, StringComparer.Ordinal)
            .ToList();
        var ids = rows.ConvertAll(a => a.Id);
        var live = await hives.ListAsync(
            h => ids.Contains(h.ApiaryId) && (h.Status == "active" || h.Status == "orphaned" || h.Status == "queenless_cell"),
            cancellationToken).ConfigureAwait(false);
        var locks = await guard.LockedHivesAsync(ids, DateOnly.FromDateTime(clock.UtcNow), cancellationToken).ConfigureAwait(false);
        var overlaps = ForagingGeometry.Overlaps(rows);

        return new ApiaryMapDto(
            [
                .. rows.Select(a => new MapApiaryDto(
                    a.Id,
                    a.Code,
                    a.Name,
                    a.Country,
                    a.ApiaryType,
                    a.Latitude,
                    a.Longitude,
                    a.ForagingRadiusM,
                    live.Count(h => h.ApiaryId == a.Id),
                    locks.Keys.Intersect(live.Where(h => h.ApiaryId == a.Id).Select(h => h.Id)).Count(),
                    overlaps.Count(o => o.ApiaryId == a.Id || o.OtherApiaryId == a.Id))),
            ],
            overlaps);
    }
}
