// <copyright file="AssociationFivePerMilleAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>An amount of the 5x1000 received by the association ("assoc_five_per_mille_allocations").</summary>
public sealed class AssociationFivePerMilleAllocation : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the reference year.</summary>
    public string ReferenceYear { get; set; } = string.Empty;

    /// <summary>Gets or sets the day it was received.</summary>
    public DateOnly ReceivedOn { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets cash or bank.</summary>
    public string? PaymentMethod { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the ledger entry.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets the version that keeps concurrent expenses within the amount.</summary>
    public int LockVersion { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
