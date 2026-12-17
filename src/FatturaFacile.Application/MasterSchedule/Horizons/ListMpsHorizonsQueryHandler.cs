// <copyright file="ListMpsHorizonsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.MasterSchedule.Common;
using FatturaFacile.Domain.MasterSchedule;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MasterSchedule.Horizons;

/// <summary>Handles <see cref="ListMpsHorizonsQuery"/>.</summary>
/// <param name="horizons">The horizons.</param>
/// <param name="schedules">The schedules.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListMpsHorizonsQueryHandler(IRepository<MpsPlanningHorizon> horizons, IRepository<MpsItemSchedule> schedules, IMapper mapper)
    : IRequestHandler<ListMpsHorizonsQuery, IReadOnlyList<MpsHorizonDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<MpsHorizonDto>> Handle(ListMpsHorizonsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<MpsHorizonDto>> HandleCoreAsync(ListMpsHorizonsQuery request, CancellationToken cancellationToken)
    {
        var activeOnly = request.ActiveOnly;
        var rows = await horizons.ListAsync(h => !activeOnly || h.IsActive, cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(h => h.Id).ToList();
        var counts = (await schedules.ListAsync(s => ids.Contains(s.HorizonId), cancellationToken).ConfigureAwait(false))
            .GroupBy(s => s.HorizonId).ToDictionary(g => g.Key, g => g.Count());
        var views = rows.OrderByDescending(h => h.HorizonStart).ThenBy(h => h.Code, StringComparer.Ordinal)
            .Select(h => mapper.Map<MpsHorizonDto>(h) with { SchedulesCount = counts.GetValueOrDefault(h.Id) });
        return [.. views];
    }
}
