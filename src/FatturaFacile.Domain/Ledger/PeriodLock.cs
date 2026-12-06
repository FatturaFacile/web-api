// <copyright file="PeriodLock.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The lock of one subledger of a fiscal period (table "period_locks", Laravel "Modules\GeneralLedger\Models\PeriodLock").
/// </summary>
/// <param name="fiscalPeriodId">The fiscal period.</param>
/// <param name="subledgerModule">The subledger (for example "GL" or "AR").</param>
/// <param name="lockedBy">The user who locks the subledger.</param>
/// <param name="lockedAt">The instant of the lock.</param>
public sealed class PeriodLock(Guid fiscalPeriodId, string subledgerModule, Guid lockedBy, DateTime lockedAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the fiscal period.
    /// </summary>
    public Guid FiscalPeriodId { get; } = fiscalPeriodId;

    /// <summary>
    /// Gets the subledger, in upper case.
    /// </summary>
    public string SubledgerModule { get; } = CatalogText.Required(subledgerModule, FiscalCalendarRules.PeriodNameMaxLength, nameof(subledgerModule)).ToUpperInvariant();

    /// <summary>
    /// Gets a value indicating whether the subledger is locked.
    /// </summary>
    public bool IsLocked { get; private set; } = true;

    /// <summary>
    /// Gets the user who locked the subledger.
    /// </summary>
    public Guid LockedBy { get; private set; } = lockedBy;

    /// <summary>
    /// Gets the instant of the lock.
    /// </summary>
    public DateTime LockedAt { get; private set; } = lockedAt;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Locks the subledger again.
    /// </summary>
    /// <param name="by">The user who locks it.</param>
    /// <param name="at">The instant of the lock.</param>
    public void Lock(Guid by, DateTime at)
    {
        IsLocked = true;
        LockedBy = by;
        LockedAt = at;
    }

    /// <summary>
    /// Unlocks the subledger.
    /// </summary>
    public void Unlock() => IsLocked = false;
}
