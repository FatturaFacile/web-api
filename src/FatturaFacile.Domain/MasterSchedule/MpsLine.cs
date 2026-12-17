// <copyright file="MpsLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MasterSchedule;

/// <summary>A released receipt, independent demand of MRP.</summary>
public sealed class MpsLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the manufacturing item.</summary>
    public Guid MfgItemId { get; set; }

    /// <summary>Gets or sets the due date.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the horizon.</summary>
    public Guid HorizonId { get; set; }

    /// <summary>Gets or sets the item schedule.</summary>
    public Guid ScheduleId { get; set; }

    /// <summary>Gets or sets the bucket.</summary>
    public Guid BucketId { get; set; }

    /// <summary>Gets or sets the release time.</summary>
    public DateTime ReleasedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
