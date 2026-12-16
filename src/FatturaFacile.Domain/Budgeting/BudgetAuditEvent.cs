// <copyright file="BudgetAuditEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Budgeting;

/// <summary>One entry of the audit trail of the budget control (Laravel "budget_audit_events").</summary>
public sealed class BudgetAuditEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the kind of record, one of <see cref="BudgetAuditSubjects"/>.</summary>
    public string SubjectType { get; set; } = BudgetAuditSubjects.Version;

    /// <summary>Gets or sets the record.</summary>
    public Guid SubjectId { get; set; }

    /// <summary>Gets or sets what was done.</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>Gets or sets the status before.</summary>
    public string? FromStatus { get; set; }

    /// <summary>Gets or sets the status after.</summary>
    public string? ToStatus { get; set; }

    /// <summary>Gets or sets who acted.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets why.</summary>
    public string? Comment { get; set; }

    /// <summary>Gets or sets the details as JSON.</summary>
    public string? PayloadJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
