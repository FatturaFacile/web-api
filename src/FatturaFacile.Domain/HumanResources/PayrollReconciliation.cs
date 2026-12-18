// <copyright file="PayrollReconciliation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>
/// The snapshot stored when a payroll month is locked after the reconciliation (quadratura): the payable hours per employee, the
/// anomalies found at lock time and the acknowledged reason when blocking anomalies were overridden. Several rows may exist for a
/// month (reopened and locked again): only the latest is active.
/// </summary>
public sealed class PayrollReconciliation : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the month (1 to 12).</summary>
    public int Month { get; set; }

    /// <summary>Gets or sets the monthly closing of the working time that the lock made.</summary>
    public Guid? TimePeriodClosingId { get; set; }

    /// <summary>Gets or sets the status (see <see cref="PayrollReconciliationStatuses"/>).</summary>
    public string Status { get; set; } = PayrollReconciliationStatuses.Active;

    /// <summary>Gets or sets how many blocking anomalies the month had.</summary>
    public int BlockingCount { get; set; }

    /// <summary>Gets or sets how many warnings the month had.</summary>
    public int WarningCount { get; set; }

    /// <summary>Gets or sets the reason that overrode the blocking anomalies.</summary>
    public string? OverrideReason { get; set; }

    /// <summary>Gets or sets the instant of the lock.</summary>
    public DateTime? LockedAt { get; set; }

    /// <summary>Gets or sets who locked the month.</summary>
    public Guid? LockedBy { get; set; }

    /// <summary>Gets or sets the payable hours of the whole company, as JSON.</summary>
    public string? Totals { get; set; }

    /// <summary>Gets or sets the employees with their payable hours, as JSON.</summary>
    public string? Employees { get; set; }

    /// <summary>Gets or sets the anomalies at lock time, as JSON.</summary>
    public string? Anomalies { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
