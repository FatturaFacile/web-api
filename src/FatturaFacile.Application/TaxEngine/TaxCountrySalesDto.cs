// <copyright file="TaxCountrySalesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Revenue of a destination country.</summary>
/// <param name="CountryIso2">The country.</param>
/// <param name="RevenueEur">Revenue.</param>
/// <param name="B2cRevenueEur">To consumers.</param>
/// <param name="B2bRevenueEur">To others.</param>
/// <param name="VatCollectedEur">VAT.</param>
/// <param name="TransactionCount">Documents.</param>
public sealed record TaxCountrySalesDto(
    string CountryIso2,
    decimal RevenueEur,
    decimal B2cRevenueEur,
    decimal B2bRevenueEur,
    decimal VatCollectedEur,
    int TransactionCount);
