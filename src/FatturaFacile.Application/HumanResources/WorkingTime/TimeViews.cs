// <copyright file="TimeViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Builds the views of the working time records.</summary>
/// <param name="events">The clock events.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class TimeViews(IRepository<ClockEvent> events, IGridQuery gridQuery, IMapper mapper)
{
    /// <summary>Lists the clock events of a user, oldest first.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="from">The first local day, inclusive.</param>
    /// <param name="to">The last local day, inclusive.</param>
    /// <param name="includeVoided">Whether deleted and replaced events are listed too.</param>
    /// <param name="grid">The grid request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    public Task<GridResult<ClockEventDto>> EventsAsync(Guid userId, DateOnly? from, DateOnly? to, bool includeVoided, GridRequest grid, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(grid);
        return EventsCoreAsync(userId, from, to, includeVoided, grid, cancellationToken);
    }

    /// <summary>Builds the view of an event.</summary>
    /// <param name="value">The event.</param>
    /// <returns>The view.</returns>
    public ClockEventDto View(ClockEvent value) => mapper.Map<ClockEventDto>(value);

    private async Task<GridResult<ClockEventDto>> EventsCoreAsync(Guid userId, DateOnly? from, DateOnly? to, bool includeVoided, GridRequest grid, CancellationToken cancellationToken)
    {
        var query = events.Query().Where(x => x.UserId == userId);
        if (!includeVoided)
        {
            query = query.Where(x => x.VoidedAt == null);
        }

        if (from is { } first)
        {
            var start = TimeClock.StartOfDayUtc(first);
            query = query.Where(x => x.OccurredAt >= start);
        }

        if (to is { } last)
        {
            var end = TimeClock.StartOfDayUtc(last.AddDays(1));
            query = query.Where(x => x.OccurredAt < end);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderBy(x => x.OccurredAt).ThenBy(x => x.CreatedAt).ThenBy(x => x.Id), TimeListing.Events, grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(View);
    }
}
