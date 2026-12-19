// <copyright file="ExpenseAuditLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>An entry of the history of an expense report.</summary>
public sealed class ExpenseAuditLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the report.</summary>
    public Guid ExpenseReportId { get; set; }

    /// <summary>Gets or sets the line the entry is about.</summary>
    public Guid? ExpenseLineId { get; set; }

    /// <summary>Gets or sets the action.</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>Gets or sets the status before the action.</summary>
    public string? FromStatus { get; set; }

    /// <summary>Gets or sets the status after the action.</summary>
    public string? ToStatus { get; set; }

    /// <summary>Gets or sets who did it.</summary>
    public Guid? ActorId { get; set; }

    /// <summary>Gets or sets the details as JSON.</summary>
    public string? PayloadJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
