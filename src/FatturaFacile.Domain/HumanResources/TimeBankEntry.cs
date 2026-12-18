// <copyright file="TimeBankEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>
/// One line of the append-only time bank ledger (banca ore): signed minutes of an employee, the working time identity being the
/// user. Credits are positive; time off, expiry and negative adjustments are negative. A wrong line is corrected with a new
/// adjustment, it is never changed or deleted.
/// </summary>
public sealed class TimeBankEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The prefix of the source key of an expiry line, followed by the identifier of the credit it closes.</summary>
    public const string ExpiryKeyPrefix = "expiry:";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the user (the employee of the working time records).</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the kind of line (see <see cref="TimeBankEntryTypes"/>).</summary>
    public string EntryType { get; set; } = TimeBankEntryTypes.Adjustment;

    /// <summary>Gets or sets the signed minutes.</summary>
    public int Minutes { get; set; }

    /// <summary>Gets or sets the day the line counts from.</summary>
    public DateOnly EffectiveDate { get; set; }

    /// <summary>Gets or sets the last day the credit can be used, when it expires.</summary>
    public DateOnly? ExpiresOn { get; set; }

    /// <summary>Gets or sets the key that makes a conversion idempotent (for instance overtime:2026-05:OT25).</summary>
    public string? SourceKey { get; set; }

    /// <summary>Gets or sets the minutes the cap of the employee kept out of this credit.</summary>
    public int CappedMinutes { get; set; }

    /// <summary>Gets or sets the reason.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets who wrote the line; none for the system.</summary>
    public Guid? ActorId { get; set; }

    /// <summary>Gets or sets the name of who wrote the line.</summary>
    public string? ActorName { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
