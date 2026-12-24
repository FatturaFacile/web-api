// <copyright file="TaxVatCodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>A VAT code in the requested language.</summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Country">The jurisdiction.</param>
/// <param name="TaxCategory">The category.</param>
public sealed record TaxVatCodeDto(
    string Code,
    string Name,
    string Country,
    string TaxCategory);
