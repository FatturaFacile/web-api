// <copyright file="TaxJurisdictionRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MultiCountryTaxEngine;

/// <summary>A historized VAT rate of a jurisdiction ("tax_rate_versions"); shared or private to a company.</summary>
public sealed class TaxJurisdictionRate : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the jurisdiction.</summary>
    public Guid JurisdictionId { get; set; }

    /// <summary>Gets or sets the rate type, such as standard or reduced.</summary>
    public string RateType { get; set; } = string.Empty;

    /// <summary>Gets or sets the rate in percent.</summary>
    public decimal RatePercentage { get; set; }

    /// <summary>Gets or sets the UNCL5305 category.</summary>
    public string Uncl5305CategoryCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the Italian "Natura" code.</summary>
    public string? NaturaIvaCode { get; set; }

    /// <summary>Gets or sets the VATEX exemption code.</summary>
    public string? VatexCode { get; set; }

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets the translation key of the description.</summary>
    public string DescriptionKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the legal reference.</summary>
    public string? LegalReference { get; set; }

    /// <summary>Gets or sets a value indicating whether the rate is used.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
