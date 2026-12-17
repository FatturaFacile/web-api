// <copyright file="PrjResource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The rates and weekly capacity of a person working on projects.</summary>
public sealed class PrjResource : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the person.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the display name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind of resource.</summary>
    public string ResourceType { get; set; } = "human";

    /// <summary>Gets or sets the internal cost per hour.</summary>
    public decimal InternalHourlyCost { get; set; }

    /// <summary>Gets or sets the billed rate per hour.</summary>
    public decimal BillingHourlyRate { get; set; }

    /// <summary>Gets or sets the hours available per week.</summary>
    public decimal? WeeklyCapacityHours { get; set; }

    /// <summary>Gets or sets a value indicating whether the person can be planned.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
