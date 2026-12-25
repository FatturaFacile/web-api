// <copyright file="IntercompanyRunWorkflowEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Intercompany;

/// <summary>
/// The audit trail of one transition of a consolidation run.
/// </summary>
public sealed class IntercompanyRunWorkflowEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant that owns the group.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the consolidation run.</summary>
    public Guid RunId { get; set; }

    /// <summary>Gets or sets the status before the transition.</summary>
    public string FromStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets the status after the transition.</summary>
    public string ToStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets the action: advance, lock, post or reopen.</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>Gets or sets the reason of a reopening.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets who made the transition.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the position of the event in the history of the run, from 1.</summary>
    public int Sequence { get; set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
