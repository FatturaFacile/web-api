// <copyright file="TaxJurisdiction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MultiCountryTaxEngine;

/// <summary>A tax jurisdiction of the shared multi-country catalogue ("tax_jurisdictions").</summary>
public sealed class TaxJurisdiction : BaseEnterpriseEntity
{
    /// <summary>Gets or sets the ISO 3166-1 alpha-2 country code.</summary>
    public string CountryCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the region code.</summary>
    public string? RegionCode { get; set; }

    /// <summary>Gets or sets the translation key of the name.</summary>
    public string NameKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the currency.</summary>
    public string CurrencyCode { get; set; } = "EUR";

    /// <summary>Gets or sets a value indicating whether the country is in the EU.</summary>
    public bool IsEuMember { get; set; }

    /// <summary>Gets or sets a value indicating whether the country is in the EEA.</summary>
    public bool IsEeaMember { get; set; }

    /// <summary>Gets or sets a value indicating whether the One Stop Shop applies.</summary>
    public bool OssSupported { get; set; }

    /// <summary>Gets or sets a value indicating whether the Import One Stop Shop applies.</summary>
    public bool IossSupported { get; set; }

    /// <summary>Gets or sets the EU distance selling threshold in euro.</summary>
    public decimal? DistanceSellingThresholdEur { get; set; }

    /// <summary>Gets or sets the mail-order threshold in the local currency.</summary>
    public decimal? MailOrderThresholdLocal { get; set; }

    /// <summary>Gets or sets the Peppol electronic address scheme.</summary>
    public string? PeppolSchemeId { get; set; }

    /// <summary>Gets or sets a value indicating whether the jurisdiction is offered.</summary>
    public bool IsActive { get; set; } = true;
}
