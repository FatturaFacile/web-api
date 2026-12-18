// <copyright file="GetTimePresenceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>
/// Handles <see cref="GetTimePresenceQuery"/>: the last event of each user in the last two local days decides, so a night
/// shift counts and a forgotten exit of last week does not. Only the owners and administrators see the presence.
/// </summary>
/// <param name="actors">The actors.</param>
/// <param name="events">The clock events.</param>
/// <param name="names">The names.</param>
/// <param name="clock">The clock.</param>
public sealed class GetTimePresenceQueryHandler(TimeActors actors, IRepository<ClockEvent> events, TimeNames names, TimeProvider clock)
    : IRequestHandler<GetTimePresenceQuery, IReadOnlyList<TimePresenceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<TimePresenceDto>> Handle(GetTimePresenceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<TimePresenceDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var now = clock.GetUtcNow().UtcDateTime;
        var since = TimeClock.StartOfDayUtc(TimeClock.LocalDay(now).AddDays(-1));
        var recent = await events.ListAsync(x => x.VoidedAt == null && x.OccurredAt >= since && x.OccurredAt <= now, cancellationToken).ConfigureAwait(false);
        var last = recent
            .GroupBy(x => x.UserId)
            .Select(x => x.OrderByDescending(e => e.OccurredAt).ThenByDescending(e => e.CreatedAt).ThenByDescending(e => e.Id).First())
            .Where(x => !string.Equals(x.EventType, ClockEventTypes.Out, StringComparison.Ordinal))
            .ToList();
        var userNames = await names.ForAsync(last.Select(x => x.UserId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. last
                .Select(x => new TimePresenceDto(
                    x.UserId,
                    userNames.GetValueOrDefault(x.UserId, string.Empty),
                    string.Equals(x.EventType, ClockEventTypes.BreakStart, StringComparison.Ordinal) ? "on_break" : "working",
                    TimeClock.Format(x.OccurredAt),
                    x.Source))
                .OrderBy(x => x.EmployeeName, StringComparer.Ordinal),
        ];
    }
}
