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
        var (items, counts) = PpeAlertScanner.Scan(rows, today);
        var check = await checks.ForDayAsync(today, cancellationToken).ConfigureAwait(false);
        return new PpeAlertsDto(items, counts, check is not null);
    }
}
