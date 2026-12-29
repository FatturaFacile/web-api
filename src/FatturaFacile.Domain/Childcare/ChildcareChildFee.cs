// <copyright file="ChildcareChildFee.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Childcare;

/// <summary>The fee plan of a child for a period (table "cc_child_fees").</summary>
public sealed class ChildcareChildFee : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the child.</summary>
    public Guid ChildId { get; set; }

    /// <summary>Gets or sets the fee plan.</summary>
    public Guid FeePlanId { get; set; }

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
