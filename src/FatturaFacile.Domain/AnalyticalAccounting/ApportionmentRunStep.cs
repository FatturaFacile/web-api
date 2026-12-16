// <copyright file="ApportionmentRunStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AnalyticalAccounting;

/// <summary>The trace of one step of a run: the pool of the sender and what was apportioned. The Laravel table "apportionment_run_steps".</summary>
public sealed class ApportionmentRunStep : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the run.</summary>
    public Guid ApportionmentRunId { get; set; }

    /// <summary>Gets or sets the position of the step in the cascade.</summary>
    public int StepOrder { get; set; }

    /// <summary>Gets or sets the sending center.</summary>
    public Guid SourceCenterId { get; set; }

    /// <summary>Gets or sets the driver type.</summary>
    public string DriverType { get; set; } = string.Empty;

    /// <summary>Gets or sets the status: EXECUTED or SKIPPED.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the cost the sender had to apportion, with 4 decimals.</summary>
    public decimal PoolAmount { get; set; }

    /// <summary>Gets or sets the cost that was apportioned, with 4 decimals.</summary>
    public decimal AllocatedAmount { get; set; }

    /// <summary>Gets or sets the sum of the driver values of the receivers, with 4 decimals.</summary>
    public decimal DriverTotal { get; set; }

    /// <summary>Gets or sets the warnings of the step, as a JSON array.</summary>
    public string? WarningsJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
