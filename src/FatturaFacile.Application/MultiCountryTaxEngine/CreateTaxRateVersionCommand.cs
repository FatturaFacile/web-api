// <copyright file="CreateTaxRateVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Stores a rate version private to the company.</summary>
public sealed record CreateTaxRateVersionCommand : IRequest<TaxRateVersionDto>
{
    /// <summary>Gets the jurisdiction.</summary>
    public Guid? JurisdictionId { get; init; }

    /// <summary>Gets the rate type.</summary>
    public string? RateType { get; init; }

    /// <summary>Gets the rate in percent.</summary>
    public decimal? RatePercentage { get; init; }

    /// <summary>Gets the UNCL5305 category.</summary>
    public string? Uncl5305CategoryCode { get; init; }

    /// <summary>Gets the "Natura" code.</summary>
    public string? NaturaIvaCode { get; init; }

    /// <summary>Gets the VATEX code.</summary>
    public string? VatexCode { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly? ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? ValidTo { get; init; }

    /// <summary>Gets the description key.</summary>
    public string? DescriptionKey { get; init; }

    /// <summary>Gets the legal reference.</summary>
    public string? LegalReference { get; init; }
}
