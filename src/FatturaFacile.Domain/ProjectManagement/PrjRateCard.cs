// <copyright file="PrjRateCard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>An hourly cost and billing rate of a person or role, for one project or for the company.</summary>
public sealed class PrjRateCard : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project, empty for a company rate.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets the person, empty for a role rate.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the role.</summary>
    public string? Role { get; set; }

    /// <summary>Gets or sets the hourly cost.</summary>
    public decimal CostRate { get; set; }

    /// <summary>Gets or sets the hourly billing rate.</summary>
    public decimal BillRate { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
