// <copyright file="OaiCashier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>A cashier of the e-receipt flow ("oai_cashiers"), the local mirror of IT-cashiers.</summary>
public sealed class OaiCashier : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the identifier at OpenAPI.com.</summary>
    public string RemoteId { get; set; } = string.Empty;

    /// <summary>Gets or sets the fiscal identifier of the company.</summary>
    public string? FiscalId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the e-mail.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets the status reported by the service.</summary>
    public string? Status { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
