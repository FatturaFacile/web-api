// <copyright file="PeriodicTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>The totals of the reporting records.</summary>
public sealed class PeriodicTotalsDto
{
    /// <summary>Gets or sets the taxable amount.</summary>
    public decimal TaxableAmount { get; set; }

    /// <summary>Gets or sets the tax amount.</summary>
    public decimal TaxAmount { get; set; }

    /// <summary>Gets or sets the number of records.</summary>
    public int SubmissionCount { get; set; }
}
