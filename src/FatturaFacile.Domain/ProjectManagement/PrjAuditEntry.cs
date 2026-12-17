// <copyright file="PrjAuditEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>An entry of the business audit trail of a project (table "prj_audit_entries").</summary>
public sealed class PrjAuditEntry : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets who acted.</summary>
    public Guid? ActorUserId { get; set; }

    /// <summary>Gets or sets the event.</summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the state before, as a JSON object.</summary>
    public string? BeforeState { get; set; }

    /// <summary>Gets or sets the state after, as a JSON object.</summary>
    public string? AfterState { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
