// <copyright file="DataExportSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DataExport;

/// <summary>A recurring export: each due day it requests an export for the period it names.</summary>
public sealed class DataExportSchedule : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity, IOptimisticallyLocked
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the user the exports run for.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the dataset.</summary>
    public string Dataset { get; set; } = string.Empty;

    /// <summary>Gets or sets how often it runs.</summary>
    public string Frequency { get; set; } = string.Empty;

    /// <summary>Gets or sets the period each export covers.</summary>
    public string Period { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the schedule runs.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the next day it runs.</summary>
    public DateOnly NextRunOn { get; set; }

    /// <summary>Gets or sets when it last requested an export.</summary>
    public DateTime? LastRunAt { get; set; }

    /// <summary>Gets the version used as concurrency token.</summary>
    public int LockVersion { get; }

    /// <summary>Sets the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the company.</summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
