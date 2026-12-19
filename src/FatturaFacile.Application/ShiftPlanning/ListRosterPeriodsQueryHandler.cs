// <copyright file="ListRosterPeriodsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;
using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Handles <see cref="ListRosterPeriodsQuery"/>: the latest 200 periods first.</summary>
/// <param name="periods">The roster periods.</param>
public sealed class ListRosterPeriodsQueryHandler(IRepository<RosterSchedulePeriod> periods)
    : IRequestHandler<ListRosterPeriodsQuery, IReadOnlyList<RosterPeriodDto>>
{
    private const int Limit = 200;

    /// <inheritdoc/>
    public Task<IReadOnlyList<RosterPeriodDto>> Handle(ListRosterPeriodsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RosterPeriodDto>> HandleCoreAsync(ListRosterPeriodsQuery request, CancellationToken cancellationToken)
    {
        var type = request.PeriodType;
        var from = request.From ?? DateOnly.MinValue;
        var to = request.To ?? DateOnly.MaxValue;
        var found = await periods.ListAsync(p => (type == null || p.PeriodType == type) && p.EndDate >= from && p.StartDate <= to, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(p => p.StartDate).ThenBy(p => p.Id).Take(Limit).Select(RosterViews.PeriodOf)];
    }
}
