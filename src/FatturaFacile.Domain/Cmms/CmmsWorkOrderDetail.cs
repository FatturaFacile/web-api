// <copyright file="CmmsWorkOrderDetail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Cmms;

/// <summary>What the CMMS adds to a maintenance work order.</summary>
public sealed class CmmsWorkOrderDetail : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the work order.</summary>
    public Guid WorkOrderId { get; set; }

    /// <summary>Gets or sets the plan cycle the order was generated for, so a cycle is generated once.</summary>
    public string? CycleKey { get; set; }

    /// <summary>Gets or sets the assigned user.</summary>
    public Guid? AssignedToUserId { get; set; }

    /// <summary>Gets or sets when the work is planned.</summary>
    public DateTime? ScheduledFor { get; set; }

    /// <summary>Gets or sets the due date.</summary>
    public DateOnly? DueDate { get; set; }

    /// <summary>Gets or sets why the order waits for parts.</summary>
    public string? WaitingReason { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
