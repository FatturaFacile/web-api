// <copyright file="ManufacturingMrpRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>One regenerative MRP run over a horizon.</summary>
public sealed class ManufacturingMrpRun : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The status of a finished run.</summary>
    public const string Completed = "completed";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the run number.</summary>
    public string RunNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the run type.</summary>
    public string RunType { get; set; } = "regenerative";

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = Completed;

    /// <summary>Gets or sets the first day of the horizon.</summary>
    public DateOnly HorizonStartDate { get; set; }

    /// <summary>Gets or sets the last day of the horizon.</summary>
    public DateOnly HorizonEndDate { get; set; }

    /// <summary>Gets or sets the netted items.</summary>
    public int TotalItemsProcessed { get; set; }

    /// <summary>Gets or sets the planned orders written.</summary>
    public int TotalPlannedOrders { get; set; }

    /// <summary>Gets or sets the items with a shortage.</summary>
    public int TotalShortages { get; set; }

    /// <summary>Gets or sets the user who ran it.</summary>
    public Guid? ExecutedBy { get; set; }

    /// <summary>Gets or sets when it ran.</summary>
    public DateTime ExecutedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
