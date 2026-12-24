// <copyright file="TaxJurisdictionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>A jurisdiction with its active rates.</summary>
public sealed class TaxJurisdictionDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the country code.</summary>
    public string CountryCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the region code.</summary>
    public string? RegionCode { get; set; }

    /// <summary>Gets or sets the name key.</summary>
    public string NameKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the currency.</summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the country is in the EU.</summary>
    public bool IsEuMember { get; set; }

    /// <summary>Gets or sets a value indicating whether the country is in the EEA.</summary>
    public bool IsEeaMember { get; set; }

    /// <summary>Gets or sets a value indicating whether the One Stop Shop applies.</summary>
    public bool OssSupported { get; set; }

    /// <summary>Gets or sets a value indicating whether the Import One Stop Shop applies.</summary>
    public bool IossSupported { get; set; }

    /// <summary>Gets or sets the distance selling threshold.</summary>
    public decimal? DistanceSellingThresholdEur { get; set; }

    /// <summary>Gets or sets the mail-order threshold.</summary>
    public decimal? MailOrderThresholdLocal { get; set; }

    /// <summary>Gets or sets the Peppol scheme.</summary>
    public string? PeppolSchemeId { get; set; }

    /// <summary>Gets or sets a value indicating whether the jurisdiction is offered.</summary>
    public bool IsActive { get; set; }

    /// <summary>Gets or sets the active rates, latest first.</summary>
    public IReadOnlyList<TaxRateVersionDto> RateVersions { get; set; } = [];
}
