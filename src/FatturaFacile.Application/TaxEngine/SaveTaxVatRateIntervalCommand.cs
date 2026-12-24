// <copyright file="SaveTaxVatRateIntervalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Adds or changes a validity interval of a VAT code; a shared code is first copied into the company.</summary>
public sealed record SaveTaxVatRateIntervalCommand : IRequest<TaxVatCodeIntervalsDto>
{
    /// <summary>Gets the VAT code.</summary>
    public Guid VatCodeId { get; init; }

    /// <summary>Gets the interval to change; <see langword="null"/> adds one.</summary>
    public Guid? IntervalId { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly? ValidFromDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly? ValidToDate { get; init; }

    /// <summary>Gets the rate in percent.</summary>
    public decimal? PercentageRate { get; init; }

    /// <summary>Gets the AFC / ESTV cipher.</summary>
    public string? EstvFormCodeCh { get; init; }

    /// <summary>Gets the SDI Natura.</summary>
    public string? SdiNaturaCodeIt { get; init; }

    /// <summary>Gets a value indicating whether an earlier interval still in force is ended the day before.</summary>
    public bool? ClosePrevious { get; init; }
}
