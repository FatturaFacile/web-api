// <copyright file="SignatureTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>The signature policy of a kind of document: tier, legal framework, routing, expiry and reminders.</summary>
public sealed class SignatureTemplate : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind of document the template is for, see <see cref="SignableTypes"/>.</summary>
    public string DocumentType { get; set; } = SignableTypes.Upload;

    /// <summary>Gets or sets the tier required, see <see cref="SignatureLevels"/>.</summary>
    public string RequiredLevel { get; set; } = SignatureLevels.Fes;

    /// <summary>Gets or sets the legal framework, see <see cref="SignatureJurisdictions"/>.</summary>
    public string Jurisdiction { get; set; } = SignatureJurisdictions.Eidas;

    /// <summary>Gets or sets the provider configuration.</summary>
    public Guid? ProviderConfigId { get; set; }

    /// <summary>Gets or sets the routing, see <see cref="SignatureRoutingModes"/>.</summary>
    public string RoutingMode { get; set; } = SignatureRoutingModes.Sequential;

    /// <summary>Gets or sets the days the links live.</summary>
    public int ExpirationDays { get; set; } = 14;

    /// <summary>Gets or sets the JSON list of the days before the expiry on which a reminder is sent.</summary>
    public string? ReminderDaysJson { get; set; }

    /// <summary>Gets or sets the amount from which the template applies.</summary>
    public decimal? MinAmount { get; set; }

    /// <summary>Gets or sets the currency of the amount: CHF or EUR.</summary>
    public string? AmountCurrency { get; set; }

    /// <summary>Gets or sets a value indicating whether the template is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
