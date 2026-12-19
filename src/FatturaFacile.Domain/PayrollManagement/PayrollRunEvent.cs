// <copyright file="PayrollRunEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>A step of the life of a payroll run (calculated, approved, closed, reopened, ...), kept as an audit trail.</summary>
public sealed class PayrollRunEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the payroll run.</summary>
    public Guid PayrollRunId { get; set; }

    /// <summary>Gets or sets the action (see <see cref="PayrollRunEventActions"/>).</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>Gets or sets the reason of the action, when one was given.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets the totals of the run at that time as a JSON object.</summary>
    public string Totals { get; set; } = "{}";

    /// <summary>Gets or sets the user who did it.</summary>
    public Guid? ActorId { get; set; }

    /// <summary>Gets or sets the name of the user who did it.</summary>
    public string? ActorName { get; set; }

    /// <summary>Gets or sets when it happened.</summary>
    public DateTime OccurredAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
