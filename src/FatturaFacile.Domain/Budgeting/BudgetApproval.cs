// <copyright file="BudgetApproval.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Budgeting;

/// <summary>One step of the approval of a budget version (Laravel "budget_approvals").</summary>
public sealed class BudgetApproval : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the version.</summary>
    public Guid VersionId { get; set; }

    /// <summary>Gets or sets the action.</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>Gets or sets the status before.</summary>
    public string FromStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets the status after.</summary>
    public string ToStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets who acted.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets why.</summary>
    public string? Comment { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
