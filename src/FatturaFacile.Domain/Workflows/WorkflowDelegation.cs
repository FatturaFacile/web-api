// <copyright file="WorkflowDelegation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Workflows;

/// <summary>An out-of-office delegation: for a period and a scope the delegate decides what is assigned to the delegator.</summary>
public sealed class WorkflowDelegation : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets who is replaced.</summary>
    public Guid DelegatorUserId { get; set; }

    /// <summary>Gets or sets who stands in.</summary>
    public Guid DelegateUserId { get; set; }

    /// <summary>Gets or sets the scope, one of <see cref="WorkflowDelegationScopes"/>.</summary>
    public string Scope { get; set; } = WorkflowDelegationScopes.Everything;

    /// <summary>Gets or sets the start.</summary>
    public DateTime StartsAt { get; set; }

    /// <summary>Gets or sets the end, included.</summary>
    public DateTime EndsAt { get; set; }

    /// <summary>Gets or sets the reason.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets the subject types the delegation is narrowed to, as a JSON list.</summary>
    public string DocumentTypesJson { get; set; } = "[]";

    /// <summary>Gets or sets the highest document amount the delegate may decide.</summary>
    public decimal? AmountCap { get; set; }

    /// <summary>Gets or sets a value indicating whether the delegation was not revoked.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
