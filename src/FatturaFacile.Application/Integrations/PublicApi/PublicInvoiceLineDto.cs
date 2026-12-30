// <copyright file="PublicInvoiceLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>A line of a document.</summary>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="TaxRate">The VAT rate.</param>
/// <param name="DiscountPercentage">The discount.</param>
/// <param name="LineTotal">The net amount.</param>
public sealed record PublicInvoiceLineDto(
    string Description,
    [property: FixedScaleDecimal(4)] decimal Quantity,
    [property: FixedScaleDecimal(4)] decimal UnitPrice,
    [property: FixedScaleDecimal(2)] decimal TaxRate,
    [property: FixedScaleDecimal(2)] decimal DiscountPercentage,
    [property: FixedScaleDecimal(2)] decimal LineTotal);
