// <copyright file="AssociationFivePerMilleExpense.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>An expense paid with an allocation of the 5x1000 ("assoc_five_per_mille_expenses").</summary>
public sealed class AssociationFivePerMilleExpense : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the allocation.</summary>
    public Guid AllocationId { get; set; }

    /// <summary>Gets or sets the expense category.</summary>
    public Guid CategoryId { get; set; }

    /// <summary>Gets or sets the day of the expense.</summary>
    public DateOnly IncurredOn { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
