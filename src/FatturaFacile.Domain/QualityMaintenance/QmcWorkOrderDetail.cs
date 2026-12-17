// <copyright file="QmcWorkOrderDetail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.QualityMaintenance;

/// <summary>The quality and maintenance data of a maintenance work order of the asset module.</summary>
public sealed class QmcWorkOrderDetail : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the work order.</summary>
    public Guid WorkOrderId { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string? Title { get; set; }

    /// <summary>Gets or sets the kind of work.</summary>
    public string Kind { get; set; } = "corrective";

    /// <summary>Gets or sets the extended status.</summary>
    public string ExtendedStatus { get; set; } = "scheduled";

    /// <summary>Gets or sets the failure code.</summary>
    public string? FailureCode { get; set; }

    /// <summary>Gets or sets the symptom.</summary>
    public string? Symptom { get; set; }

    /// <summary>Gets or sets the cause.</summary>
    public string? Cause { get; set; }

    /// <summary>Gets or sets the remedy.</summary>
    public string? Remedy { get; set; }

    /// <summary>Gets or sets the non-conformity.</summary>
    public Guid? NcrId { get; set; }

    /// <summary>Gets or sets the condition rule.</summary>
    public Guid? ConditionRuleId { get; set; }

    /// <summary>Gets or sets a value indicating whether the work stops the asset.</summary>
    public bool StopsAsset { get; set; }

    /// <summary>Gets or sets the downtime entered by hand.</summary>
    public int ManualDowntimeMinutes { get; set; }

    /// <summary>Gets or sets since when parts are awaited.</summary>
    public DateTime? WaitingPartsSince { get; set; }

    /// <summary>Gets or sets who verified the work.</summary>
    public Guid? VerifiedBy { get; set; }

    /// <summary>Gets or sets when the work was verified.</summary>
    public DateTime? VerifiedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
