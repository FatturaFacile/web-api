// <copyright file="HiveDtoFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Builds hive views: apiary, withdrawal lock of today and colony alerts.
/// </summary>
/// <param name="apiaries">The apiaries.</param>
/// <param name="guard">The withdrawal guard.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class HiveDtoFactory(IRepository<Apiary> apiaries, WithdrawalGuard guard, IDateTimeProvider clock, IMapper mapper)
{
    /// <summary>Builds the views of some hives.</summary>
    /// <param name="hives">The hives.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views in the order of the hives.</returns>
    public Task<IReadOnlyList<HiveDto>> CreateAsync(IReadOnlyList<Hive> hives, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(hives);
        return CreateCoreAsync(hives, cancellationToken);
    }

    /// <summary>Builds the view of one hive.</summary>
    /// <param name="hive">The hive.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public async Task<HiveDto> CreateAsync(Hive hive, CancellationToken cancellationToken) =>
        (await CreateAsync([hive], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<HiveDto>> CreateCoreAsync(IReadOnlyList<Hive> hives, CancellationToken cancellationToken)
    {
        if (hives.Count == 0)
        {
            return [];
        }

        var today = DateOnly.FromDateTime(clock.UtcNow);
        var apiaryIds = hives.Select(h => h.ApiaryId).Distinct().ToList();
        var byId = (await apiaries.ListAsync(a => apiaryIds.Contains(a.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(a => a.Id);
        var locks = await guard.LockedHivesAsync(apiaryIds, today, cancellationToken).ConfigureAwait(false);

        return
        [
            .. hives.Select(hive => mapper.Map<HiveDto>(hive) with
            {
                Apiary = byId.TryGetValue(hive.ApiaryId, out var apiary) ? new HiveApiaryDto(apiary.Id, apiary.Code, apiary.Name) : null,
                WithdrawalLock = locks.TryGetValue(hive.Id, out var treatment)
                    ? new HiveLockDto(treatment.WithdrawalEndDate, treatment.Product, Math.Max(0, treatment.WithdrawalEndDate.DayNumber - today.DayNumber))
                    : null,
                Alerts = ColonyAlerts.Evaluate(
                    new ColonyFacts(hive.BroodFrames, hive.SupersCount, hive.StrengthScore, hive.QueenStatus, hive.QueenYear),
                    today.Year),
            }),
        ];
    }
}
