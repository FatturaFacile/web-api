// <copyright file="TaxRateVersionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>A rate of a jurisdiction.</summary>
public sealed class TaxRateVersionDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the company; empty for the shared catalogue.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Gets or sets the jurisdiction.</summary>
    public Guid JurisdictionId { get; set; }

    /// <summary>Gets or sets the rate type.</summary>
    public string RateType { get; set; } = string.Empty;

    /// <summary>Gets or sets the rate in percent.</summary>
    public decimal RatePercentage { get; set; }

    /// <summary>Gets or sets the UNCL5305 category.</summary>
    public string Uncl5305CategoryCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the "Natura" code.</summary>
    public string? NaturaIvaCode { get; set; }

    /// <summary>Gets or sets the VATEX code.</summary>
    public string? VatexCode { get; set; }

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets the description key.</summary>
    public string DescriptionKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the legal reference.</summary>
    public string? LegalReference { get; set; }

    /// <summary>Gets or sets a value indicating whether the rate is used.</summary>
    public bool IsActive { get; set; }

    /// <summary>Gets or sets the creation time.</summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>Gets or sets the last change.</summary>
    public DateTime? UpdatedAt { get; set; }
}
