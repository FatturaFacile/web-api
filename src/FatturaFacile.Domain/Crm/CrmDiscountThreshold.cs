// <copyright file="CrmDiscountThreshold.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>From which total discount a quote needs approval and which role approves it.</summary>
public sealed class CrmDiscountThreshold : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the total discount from which the approval is needed.</summary>
    public decimal FromDiscountPercent { get; set; }

    /// <summary>Gets or sets the approving role.</summary>
    public string ApproverRole { get; set; } = CrmApproverRoles.SalesManager;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
