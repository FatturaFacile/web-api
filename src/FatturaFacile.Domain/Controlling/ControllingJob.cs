// <copyright file="ControllingJob.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Controlling;

/// <summary>A job (commessa) whose revenue and costs the analytical ledger collects. The Laravel table "analytical_jobs".</summary>
public sealed class ControllingJob : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique in the tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the customer the job is for.</summary>
    public Guid? CustomerId { get; set; }

    /// <summary>Gets or sets the sales order the job comes from.</summary>
    public Guid? SalesOrderId { get; set; }

    /// <summary>Gets or sets the cost center that owns the job.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the status: planned, in_progress, completed or closed.</summary>
    public string Status { get; set; } = "planned";

    /// <summary>Gets or sets the day the job starts.</summary>
    public DateOnly? StartDate { get; set; }

    /// <summary>Gets or sets the day the job ends.</summary>
    public DateOnly? EndDate { get; set; }

    /// <summary>Gets or sets the value of the contract.</summary>
    public decimal ContractValue { get; set; }

    /// <summary>Gets or sets the cost the job was estimated at.</summary>
    public decimal EstimatedCostBudget { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
