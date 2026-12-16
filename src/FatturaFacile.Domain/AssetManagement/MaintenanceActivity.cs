// <copyright file="MaintenanceActivity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>The activity log of a completed work order.</summary>
public sealed class MaintenanceActivity : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the work order.</summary>
    public Guid WorkOrderId { get; set; }

    /// <summary>Gets or sets the asset.</summary>
    public Guid AssetId { get; set; }

    /// <summary>Gets or sets the code.</summary>
    public string ActivityCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the type: inspection or repair.</summary>
    public string ActivityType { get; set; } = "inspection";

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets who did the work.</summary>
    public Guid? PerformedBy { get; set; }

    /// <summary>Gets or sets the duration in hours.</summary>
    public decimal DurationHours { get; set; }

    /// <summary>Gets or sets the labour cost.</summary>
    public decimal LaborCost { get; set; }

    /// <summary>Gets or sets the cost of the spare parts.</summary>
    public decimal SparePartsCost { get; set; }

    /// <summary>Gets or sets the consumed parts as JSON.</summary>
    public string? SparePartsConsumedJson { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = MaintenanceStatuses.Completed;

    /// <summary>Gets or sets when the work was completed.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Assigns the company.</summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
