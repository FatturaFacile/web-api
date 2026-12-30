// <copyright file="VatValidationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>The outcome of a VAT / UID number check.</summary>
public sealed class VatValidationDto
{
    /// <summary>Gets or sets a value indicating whether the number is accepted.</summary>
    public bool IsValid { get; set; }

    /// <summary>Gets or sets the registry.</summary>
    public string RegistryType { get; set; } = string.Empty;

    /// <summary>Gets or sets the country.</summary>
    public string CountryCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the normalised number.</summary>
    public string VatNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets CACHE or FORMAT_FALLBACK.</summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>Gets or sets the trader name; a format check does not know it.</summary>
    public string? TraderName { get; set; }

    /// <summary>Gets or sets the consultation number; a format check has none.</summary>
    public string? ConsultationNumber { get; set; }

    /// <summary>Gets or sets when the number was checked.</summary>
    public DateTime ValidatedAt { get; set; }
}
