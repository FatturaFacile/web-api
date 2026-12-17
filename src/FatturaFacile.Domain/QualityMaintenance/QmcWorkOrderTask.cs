// <copyright file="QmcWorkOrderTask.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.QualityMaintenance;

/// <summary>A checklist step of a maintenance work order.</summary>
public sealed class QmcWorkOrderTask : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the work order.</summary>
    public Guid WorkOrderId { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the step is mandatory.</summary>
    public bool IsRequired { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the step is done.</summary>
    public bool IsDone { get; set; }

    /// <summary>Gets or sets who did the step.</summary>
    public Guid? DoneBy { get; set; }

    /// <summary>Gets or sets when the step was done.</summary>
    public DateTime? DoneAt { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the position.</summary>
    public int SortOrder { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
