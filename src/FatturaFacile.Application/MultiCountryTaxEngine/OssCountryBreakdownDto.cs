// <copyright file="OssCountryBreakdownDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>The OSS totals of one Member State of consumption.</summary>
public sealed class OssCountryBreakdownDto
{
    /// <summary>Gets or sets the country.</summary>
    public string CountryCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the taxable amount.</summary>
    public decimal TaxableAmount { get; set; }

    /// <summary>Gets or sets the tax amount.</summary>
    public decimal TaxAmount { get; set; }

    /// <summary>Gets or sets the number of records.</summary>
    public int TransactionCount { get; set; }
}
