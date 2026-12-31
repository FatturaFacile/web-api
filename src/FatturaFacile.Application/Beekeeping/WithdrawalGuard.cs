// <copyright file="WithdrawalGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The hard block of the veterinary register: while a hive (or its whole apiary) is inside the withdrawal period of an
/// anti-varroa treatment (treatment date &lt;= date &lt; withdrawal end date) no honey super may be placed on it and
/// no honey may be harvested or extracted from it.
/// </summary>
/// <param name="treatments">The varroa treatments.</param>
/// <param name="hives">The hives.</param>
public sealed class WithdrawalGuard(IRepository<VarroaTreatment> treatments, IRepository<Hive> hives)
{
    /// <summary>The hives of some apiaries locked on a date, each with the treatment ending last.</summary>
    /// <param name="apiaryIds">The apiaries.</param>
    /// <param name="date">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The locking treatment by hive identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, VarroaTreatment>> LockedHivesAsync(
        IReadOnlyCollection<Guid> apiaryIds,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(apiaryIds);
        return LockedHivesCoreAsync(apiaryIds, date, cancellationToken);
    }

    /// <summary>Fails when a treatment of the apiary locks the hive on a date.</summary>
    /// <param name="hive">The hive; a new hive is covered only by a whole-apiary treatment.</param>
    /// <param name="date">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task EnsureCanPlaceSupersAsync(Hive hive, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(hive);
        return EnsureCanPlaceSupersCoreAsync(hive, date, cancellationToken);
    }

    /// <summary>Fails when any hive of the apiary is locked on a date.</summary>
    /// <param name="apiaryId">The apiary.</param>
    /// <param name="date">The harvest or extraction date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">A hive is in withdrawal.</exception>
    public async Task EnsureCanHarvestAsync(Guid apiaryId, DateOnly date, CancellationToken cancellationToken)
    {
        var locked = await LockedHivesCoreAsync([apiaryId], date, cancellationToken).ConfigureAwait(false);
        if (locked.Count == 0)
        {
            return;
        }

        var ids = locked.Keys.ToList();
        var codes = (await hives.ListAsync(h => ids.Contains(h.Id), cancellationToken).ConfigureAwait(false))
            .Select(h => h.Code)
            .Order(StringComparer.Ordinal);
        throw BeekeepingErrors.HarvestBlocked(string.Join(", ", codes), locked.Values.Max(t => t.WithdrawalEndDate));
    }

    private static bool Covers(VarroaTreatment treatment, Guid hiveId) =>
        treatment.WholeApiary || BeekeepingJson.ReadStrings(treatment.HiveIdsJson).Select(Guid.Parse).Contains(hiveId);

    private async Task<IReadOnlyDictionary<Guid, VarroaTreatment>> LockedHivesCoreAsync(
        IReadOnlyCollection<Guid> apiaryIds,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        var active = await treatments.ListAsync(
            t => apiaryIds.Contains(t.ApiaryId) && t.TreatmentDate <= date && t.WithdrawalEndDate > date,
            cancellationToken).ConfigureAwait(false);
        var locked = new Dictionary<Guid, VarroaTreatment>();
        if (active.Count == 0)
        {
            return locked;
        }

        var candidates = await hives.ListAsync(
            h => apiaryIds.Contains(h.ApiaryId) && h.Status != "dead" && h.Status != "sold" && h.Status != "united",
            cancellationToken).ConfigureAwait(false);
        var byEnd = active.OrderByDescending(t => t.WithdrawalEndDate).ToList();

        foreach (var hive in candidates)
        {
            var match = byEnd.Find(t => t.ApiaryId == hive.ApiaryId && Covers(t, hive.Id));
            if (match is not null)
            {
                locked[hive.Id] = match;
            }
        }

        return locked;
    }

    private async Task EnsureCanPlaceSupersCoreAsync(Hive hive, DateOnly date, CancellationToken cancellationToken)
    {
        if (BeekeepingVocabulary.IsGoneStatus(hive.Status))
        {
            return;
        }

        var apiaryId = hive.ApiaryId;
        var active = await treatments.ListAsync(
            t => t.ApiaryId == apiaryId && t.TreatmentDate <= date && t.WithdrawalEndDate > date,
            cancellationToken).ConfigureAwait(false);
        var treatment = active.Where(t => Covers(t, hive.Id)).MaxBy(t => t.WithdrawalEndDate);

        if (treatment is not null)
        {
            throw BeekeepingErrors.SupersBlocked(hive.Code, treatment.WithdrawalEndDate, treatment.Product);
        }
    }
}
