// <copyright file="TaxVatRateIntervalRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>A rate interval of a VAT code in the catalogue.</summary>
public sealed class TaxVatRateIntervalRowDto
{
    /// <summary>Gets or sets the interval.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly ValidFromDate { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly? ValidToDate { get; set; }

    /// <summary>Gets or sets the rate in percent.</summary>
    public decimal PercentageRate { get; set; }

    /// <summary>Gets or sets the AFC / ESTV cipher.</summary>
    public string? EstvFormCodeCh { get; set; }

    /// <summary>Gets or sets the SDI Natura.</summary>
    public string? SdiNaturaCodeIt { get; set; }

    /// <summary>Gets or sets a value indicating whether it is shared reference data.</summary>
    public bool IsGlobal { get; set; }
}
