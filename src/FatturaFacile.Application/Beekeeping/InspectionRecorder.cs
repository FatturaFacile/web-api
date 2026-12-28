// <copyright file="InspectionRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Records hive inspections: updates the colony figures of the hive, raises the alerts and refuses to place honey
/// supers on a hive inside a withdrawal period. The caller saves the unit of work.
/// </summary>
/// <param name="inspections">The inspections.</param>
/// <param name="hives">The hives.</param>
/// <param name="guard">The withdrawal guard.</param>
/// <param name="clock">The clock.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="mapper">The mapper.</param>
public sealed class InspectionRecorder(
    IRepository<HiveInspection> inspections,
    IRepository<Hive> hives,
    WithdrawalGuard guard,
    IDateTimeProvider clock,
    ICurrentUserService currentUser,
    IMapper mapper)
{
    /// <summary>Stages the inspection of a hive.</summary>
    /// <param name="hive">The tracked hive.</param>
    /// <param name="input">The observations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The inspection view.</returns>
    public Task<HiveInspectionDto> RecordAsync(Hive hive, InspectionInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(hive);
        ArgumentNullException.ThrowIfNull(input);
        return RecordCoreAsync(hive, input, cancellationToken);
    }

    private async Task<HiveInspectionDto> RecordCoreAsync(Hive hive, InspectionInput input, CancellationToken cancellationToken)
    {
        var inspectedAt = input.InspectedAt.Value ?? clock.UtcNow;
        var added = input.SupersAdded.Value ?? 0;
        if (added > 0)
        {
            await guard.EnsureCanPlaceSupersAsync(hive, DateOnly.FromDateTime(inspectedAt), cancellationToken).ConfigureAwait(false);
        }

        var removed = input.SupersRemoved.Value ?? 0;
        var brood = input.BroodFrames.Value ?? hive.BroodFrames;
        var stores = input.StoreFrames.Value ?? hive.StoreFrames;
        var supers = Math.Max(0, hive.SupersCount + added - removed);
        var strength = input.StrengthScore.Value ?? hive.StrengthScore;
        var found = input.SwarmCellsFound.Value ?? 0;
        var destroyed = input.SwarmCellsDestroyed.Value ?? 0;
        var queenSeen = input.QueenSeen.Value ?? false;
        var eggs = input.EggsPresent.Value ?? false;
        var larvae = input.LarvaePresent.Value ?? false;

        var alerts = ColonyAlerts.Evaluate(
            new ColonyFacts(brood, supers, strength, hive.QueenStatus, hive.QueenYear)
            {
                SwarmCellsLeft = Math.Max(0, found - destroyed),
                NoBroodNorQueen = !eggs && !larvae && !queenSeen,
            },
            inspectedAt.Year);

        var inspection = new HiveInspection
        {
            HiveId = hive.Id,
            ApiaryId = hive.ApiaryId,
            InspectedAt = inspectedAt,
            OperatorId = currentUser.UserId,
            Weather = input.Weather.Value,
            TemperatureC = input.TemperatureC.Value,
            QueenSeen = queenSeen,
            EggsPresent = eggs,
            LarvaePresent = larvae,
            CappedBroodPresent = input.CappedBroodPresent.Value ?? false,
            BroodFrames = brood,
            StoreFrames = stores,
            SupersAdded = added,
            SupersRemoved = removed,
            SwarmCellsFound = found,
            SwarmCellsDestroyed = destroyed,
            FeedingType = input.FeedingType.Value,
            FeedingKg = input.FeedingKg.Value,
            StrengthScore = strength,
            Observations = input.Observations.Value,
            AlertsJson = BeekeepingJson.WriteStrings(alerts),
        };
        await inspections.AddAsync(inspection, cancellationToken).ConfigureAwait(false);

        hive.BroodFrames = brood;
        hive.StoreFrames = stores;
        hive.SupersCount = supers;
        hive.StrengthScore = strength;

        if (alerts.Contains(ColonyAlerts.Queenless, StringComparer.Ordinal) && string.Equals(hive.Status, "active", StringComparison.Ordinal))
        {
            hive.Status = "orphaned";
            hive.QueenStatus = "missing";
        }
        else if (queenSeen && string.Equals(hive.Status, "orphaned", StringComparison.Ordinal))
        {
            hive.Status = "active";
            hive.QueenStatus = "present_laying";
        }

        hives.Update(hive);
        return mapper.Map<HiveInspectionDto>(inspection);
    }
}
