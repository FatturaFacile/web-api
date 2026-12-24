// <copyright file="PreviewProRataSplitQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Previews the split of an amount across the rate changes of a VAT code; nothing is saved.</summary>
public sealed record PreviewProRataSplitQuery : IRequest<ProRataPreviewDto>
{
    /// <summary>Gets the VAT code.</summary>
    public string? VatCode { get; init; }

    /// <summary>Gets the first day of the service period.</summary>
    public DateOnly? ServicePeriodStartDate { get; init; }

    /// <summary>Gets the last day of the service period.</summary>
    public DateOnly? ServicePeriodEndDate { get; init; }

    /// <summary>Gets the net amount.</summary>
    public decimal? NetAmount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the allocation method.</summary>
    public string? AllocationMethod { get; init; }
}
