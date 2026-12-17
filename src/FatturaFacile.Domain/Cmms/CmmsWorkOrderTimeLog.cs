// <copyright file="CmmsWorkOrderTimeLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Cmms;

/// <summary>Labour booked on a work order, running while it has no end.</summary>
public sealed class CmmsWorkOrderTimeLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the work order.</summary>
    public Guid WorkOrderId { get; set; }

    /// <summary>Gets or sets who worked.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the start.</summary>
    public DateTime StartedAt { get; set; }

    /// <summary>Gets or sets the end.</summary>
    public DateTime? EndedAt { get; set; }

    /// <summary>Gets or sets the minutes, zero while running.</summary>
    public int Minutes { get; set; }

    /// <summary>Gets or sets the note.</summary>
    public string? Notes { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
