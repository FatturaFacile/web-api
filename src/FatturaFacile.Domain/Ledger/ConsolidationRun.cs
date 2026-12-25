// <copyright file="ConsolidationRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A run of a consolidation group for a fiscal period (Laravel "ConsolidationRun", table "gl_consolidation_runs"): the consolidated
/// figures of the members, the adjustments, and a fingerprint of the inputs they were made from. A locked run is frozen.
/// </summary>
/// <param name="groupId">The group.</param>
/// <param name="fiscalPeriodId">The fiscal period of the group owner.</param>
/// <param name="yearStart">The first day of the fiscal year of the period.</param>
/// <param name="periodStart">The first day of the period.</param>
/// <param name="periodEnd">The last day of the period.</param>
/// <param name="version">The version of the run of this group and period, from 1.</param>
/// <param name="groupCurrency">The currency of the group when the run was made.</param>
/// <param name="inputFingerprint">The fingerprint of the inputs.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the Laravel table are the constructor arguments of the entity.")]
public sealed class ConsolidationRun(Guid groupId, Guid fiscalPeriodId, DateOnly yearStart, DateOnly periodStart, DateOnly periodEnd, int version, string groupCurrency, string inputFingerprint) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Gets the tenant that owns the group.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the group.
    /// </summary>
    public Guid GroupId { get; } = groupId;

    /// <summary>
    /// Gets the fiscal period.
    /// </summary>
    public Guid FiscalPeriodId { get; } = fiscalPeriodId;

    /// <summary>
    /// Gets the first day of the fiscal year.
    /// </summary>
    public DateOnly YearStart { get; } = yearStart;

    /// <summary>
    /// Gets the first day of the period.
    /// </summary>
    public DateOnly PeriodStart { get; } = periodStart;

    /// <summary>
    /// Gets the last day of the period.
    /// </summary>
    public DateOnly PeriodEnd { get; } = periodEnd >= periodStart
        ? periodEnd
        : throw new ArgumentOutOfRangeException(nameof(periodEnd), periodEnd, "The period ends before it starts.");

    /// <summary>
    /// Gets the version of the run of this group and period.
    /// </summary>
    public int Version { get; } = version >= 1
        ? version
        : throw new ArgumentOutOfRangeException(nameof(version), version, "The version starts at 1.");

    /// <summary>
    /// Gets the status, see <see cref="ConsolidationVocabulary.RunStatuses"/>.
    /// </summary>
    public string Status { get; private set; } = ConsolidationVocabulary.StatusCompleted;

    /// <summary>
    /// Gets the currency the figures are in.
    /// </summary>
    public string GroupCurrency { get; } = !string.IsNullOrWhiteSpace(groupCurrency)
        ? groupCurrency
        : throw new ArgumentException("The group currency is required.", nameof(groupCurrency));

    /// <summary>
    /// Gets the fingerprint of the inputs the run was made from.
    /// </summary>
    public string InputFingerprint { get; } = !string.IsNullOrWhiteSpace(inputFingerprint)
        ? inputFingerprint
        : throw new ArgumentException("The fingerprint is required.", nameof(inputFingerprint));

    /// <summary>
    /// Gets the JSON of the members of the group as they were consolidated.
    /// </summary>
    public string MembersSnapshotJson { get; private set; } = "[]";

    /// <summary>
    /// Gets the JSON of the group account mappings as they were applied.
    /// </summary>
    public string MappingsSnapshotJson { get; private set; } = "[]";

    /// <summary>
    /// Gets the JSON of the exchange rates that were used.
    /// </summary>
    public string RatesJson { get; private set; } = "[]";

    /// <summary>
    /// Gets the JSON of the warnings of the run.
    /// </summary>
    public string WarningsJson { get; private set; } = "[]";

    /// <summary>
    /// Gets the JSON of the totals of the consolidated statements.
    /// </summary>
    public string TotalsJson { get; private set; } = "{}";

    /// <summary>
    /// Gets the JSON of the group inputs (policies, acquisitions, dividends, transactions) of the run.
    /// </summary>
    public string InputsSnapshotJson { get; private set; } = "{}";

    /// <summary>
    /// Gets the moment the run was locked.
    /// </summary>
    public DateTime? LockedAt { get; private set; }

    /// <summary>
    /// Gets the user that locked the run.
    /// </summary>
    public Guid? LockedBy { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the run is locked.
    /// </summary>
    public bool IsLocked => string.Equals(Status, ConsolidationVocabulary.StatusLocked, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Stores the snapshots of the run as JSON.
    /// </summary>
    /// <param name="members">The members.</param>
    /// <param name="mappings">The group account mappings.</param>
    /// <param name="rates">The exchange rates.</param>
    /// <param name="warnings">The warnings.</param>
    /// <param name="totals">The totals.</param>
    /// <param name="inputs">The group inputs.</param>
    public void Snapshot(string members, string mappings, string rates, string warnings, string totals, string inputs)
    {
        MembersSnapshotJson = Json(members, nameof(members));
        MappingsSnapshotJson = Json(mappings, nameof(mappings));
        RatesJson = Json(rates, nameof(rates));
        WarningsJson = Json(warnings, nameof(warnings));
        TotalsJson = Json(totals, nameof(totals));
        InputsSnapshotJson = Json(inputs, nameof(inputs));
    }

    /// <summary>
    /// Locks the run.
    /// </summary>
    /// <param name="at">The moment.</param>
    /// <param name="by">The user.</param>
    /// <exception cref="InvalidOperationException">The run is locked already.</exception>
    public void Lock(DateTime at, Guid? by)
    {
        if (IsLocked)
        {
            throw new InvalidOperationException("The run is locked already.");
        }

        Status = ConsolidationVocabulary.StatusLocked;
        LockedAt = at;
        LockedBy = by;
    }

    /// <summary>
    /// Unlocks a locked run, so that it can be changed again.
    /// </summary>
    /// <exception cref="InvalidOperationException">The run is not locked.</exception>
    public void Reopen()
    {
        if (!IsLocked)
        {
            throw new InvalidOperationException("The run is not locked.");
        }

        Status = ConsolidationVocabulary.StatusCompleted;
        LockedAt = null;
        LockedBy = null;
    }

    private static string Json(string value, string parameterName) =>
        !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("The JSON is required.", parameterName);
}
