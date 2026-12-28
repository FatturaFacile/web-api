// <copyright file="OaiCompanyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>A company registered at OpenAPI.com for one country: the local mirror of the remote configuration.</summary>
public sealed class OaiCompanyConfiguration : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the country code.</summary>
    public string Country { get; set; } = OaiCountries.Italy;

    /// <summary>Gets or sets the fiscal identifier.</summary>
    public string FiscalId { get; set; } = string.Empty;

    /// <summary>Gets or sets the identifier at OpenAPI.com.</summary>
    public string? RemoteId { get; set; }

    /// <summary>Gets or sets the VAT identifier.</summary>
    public string? VatId { get; set; }

    /// <summary>Gets or sets the company name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the contact e-mail.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the registration is active.</summary>
    public bool Active { get; set; } = true;

    /// <summary>Gets or sets the JSON object of the feature flags.</summary>
    public string? FlagsJson { get; set; }

    /// <summary>Gets or sets the JSON object of the address.</summary>
    public string? AddressJson { get; set; }

    /// <summary>Gets or sets the JSON array of the Italian stores.</summary>
    public string? StoresJson { get; set; }

    /// <summary>Gets or sets the JSON array of the callback bindings, without their secrets.</summary>
    public string? ApiConfigurationsJson { get; set; }

    /// <summary>Gets or sets the tax code of the receipt authentication; the password and PIN are never stored.</summary>
    public string? ReceiptsTaxCode { get; set; }

    /// <summary>Gets or sets the JSON object of the French Annuaire registration.</summary>
    public string? AnnuaireJson { get; set; }

    /// <summary>Gets or sets when the callbacks were last bound.</summary>
    public DateTime? WebhooksRegisteredAt { get; set; }

    /// <summary>Gets or sets when the row was last mirrored from the API.</summary>
    public DateTime? LastSyncedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
