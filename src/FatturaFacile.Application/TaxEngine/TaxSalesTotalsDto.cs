// <copyright file="TaxSalesTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Totals of the period.</summary>
/// <param name="RevenueEur">Revenue.</param>
/// <param name="B2cRevenueEur">To consumers.</param>
/// <param name="B2bRevenueEur">To others.</param>
/// <param name="VatCollectedEur">VAT.</param>
/// <param name="TransactionCount">Documents.</param>
public sealed record TaxSalesTotalsDto(
    decimal RevenueEur,
    decimal B2cRevenueEur,
    decimal B2bRevenueEur,
    decimal VatCollectedEur,
    int TransactionCount);
