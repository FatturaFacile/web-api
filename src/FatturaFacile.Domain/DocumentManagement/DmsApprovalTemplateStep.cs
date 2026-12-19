// <copyright file="DmsApprovalTemplateStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>A step of an approval template.</summary>
public sealed class DmsApprovalTemplateStep : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the template.</summary>
    public Guid TemplateId { get; set; }

    /// <summary>Gets or sets the position of the step, from 1.</summary>
    public int Position { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets who decides, see <see cref="DmsApproverTypes"/>.</summary>
    public string ApproverType { get; set; } = DmsApproverTypes.User;

    /// <summary>Gets or sets the member who decides when the approver is a user.</summary>
    public Guid? ApproverUserId { get; set; }

    /// <summary>Gets or sets the role who decides when the approver is a role.</summary>
    public string? ApproverRole { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
