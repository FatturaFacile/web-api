// <copyright file="GetPpeAlertsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AdventureParks.DailyChecks;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Handles <see cref="GetPpeAlertsQuery"/>. Decommissioned items raise no alert.
/// </summary>
/// <param name="assets">The items.</param>
/// <param name="checks">The daily checks.</param>
/// <param name="clock">The clock.</param>
public sealed class GetPpeAlertsQueryHandler(IRepository<PpeAsset> assets, DailyCheckReader checks, IDateTimeProvider clock)
    : IRequestHandler<GetPpeAlertsQuery, PpeAlertsDto>
{
    /// <inheritdoc/>
    public async Task<PpeAlertsDto> Handle(GetPpeAlertsQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var rows = await assets.ListAsync(a => a.Status != PpeStatuses.Decommissioned, cancellationToken).ConfigureAwait(false);
        var items = new List<PpeAlertDto>();
        foreach (var asset in rows.OrderBy(a => a.SerialCode, StringComparer.Ordinal))
        {
            Add(items, asset, asset.ManufacturerMaxLifespanDate, today, PpeAlertTypes.LifespanExpired, PpeAlertTypes.LifespanExpiring);
            if (asset.NextInspectionDueDate is { } due)
            {
                Add(items, asset, due, today, PpeAlertTypes.InspectionOverdue, PpeAlertTypes.InspectionDueSoon);
            }
        }

        var counts = new PpeAlertCountsDto(
            Count(items, PpeAlertTypes.LifespanExpiring),
            Count(items, PpeAlertTypes.LifespanExpired),
            Count(items, PpeAlertTypes.InspectionDueSoon),
            Count(items, PpeAlertTypes.InspectionOverdue));
        var check = await checks.ForDayAsync(today, cancellationToken).ConfigureAwait(false);
        return new PpeAlertsDto(items, counts, check is not null);
    }

    private static int Count(List<PpeAlertDto> items, string type) => items.Count(i => string.Equals(i.Type, type, StringComparison.Ordinal));

    private static void Add(List<PpeAlertDto> items, PpeAsset asset, DateOnly deadline, DateOnly today, string passed, string near)
    {
        var days = deadline.DayNumber - today.DayNumber;
        if (days <= AdventureParksDefaults.AlertDays)
        {
            items.Add(new PpeAlertDto(days < 0 ? passed : near, asset.Id, asset.SerialCode, asset.Category, deadline, days));
        }
    }
}
