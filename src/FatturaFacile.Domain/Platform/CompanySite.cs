// <copyright file="CompanySite.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>An operational site of a company: headquarters, branch, plant, warehouse or office (table "company_sites").</summary>
/// <remarks>
/// The company is a plain column, not the company query filter: a site is addressed through its company, whose access is
/// checked explicitly, whatever company is active.
/// </remarks>
public sealed class CompanySite : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the company.</summary>
    public Guid CompanyId { get; set; }

    /// <summary>Gets or sets the code, unique among the sites of the company.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the type, one of <see cref="CompanySiteTypes"/>.</summary>
    public string SiteType { get; set; } = CompanySiteTypes.Branch;

    /// <summary>Gets or sets the street address.</summary>
    public string? AddressLine { get; set; }

    /// <summary>Gets or sets the city.</summary>
    public string? City { get; set; }

    /// <summary>Gets or sets the postal code.</summary>
    public string? PostalCode { get; set; }

    /// <summary>Gets or sets the province or canton.</summary>
    public string? Province { get; set; }

    /// <summary>Gets or sets the ISO 3166-1 alpha-2 country.</summary>
    public string Country { get; set; } = "IT";

    /// <summary>Gets or sets the cost center of the site.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the profit center of the site.</summary>
    public Guid? ProfitCenterId { get; set; }

    /// <summary>Gets or sets a value indicating whether the site is active.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
