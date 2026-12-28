// <copyright file="GovSodWaiver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Governance;

/// <summary>
/// A time-boxed exception (table "gov_sod_exceptions") that lets one member hold the conflicting duties of a rule,
/// approved by somebody else.
/// </summary>
public sealed class GovSodWaiver : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the version that stops concurrent changes from losing each other.</summary>
    public int LockVersion { get; }

    /// <summary>Gets or sets the rule.</summary>
    public Guid RuleId { get; set; }

    /// <summary>Gets or sets the member it covers.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets why it was granted.</summary>
    public string Justification { get; set; } = string.Empty;

    /// <summary>Gets or sets who approved it.</summary>
    public Guid ApprovedBy { get; set; }

    /// <summary>Gets or sets the last day it is valid.</summary>
    public DateOnly ExpiresAt { get; set; }

    /// <summary>Gets or sets when it was revoked.</summary>
    public DateTime? RevokedAt { get; set; }

    /// <summary>Tells whether the exception covers a day.</summary>
    /// <param name="day">The day.</param>
    /// <returns>True while it is neither revoked nor expired.</returns>
    public bool IsActiveOn(DateOnly day) => RevokedAt is null && ExpiresAt >= day;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
