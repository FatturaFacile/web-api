// <copyright file="F24TaxCreditDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>A tax credit of the register.</summary>
/// <param name="Id">The credit.</param>
/// <param name="TaxCode">The code.</param>
/// <param name="ReferenceYear">The year.</param>
/// <param name="AvailableAmount">The credit available.</param>
/// <param name="UsedAmount">The credit used.</param>
/// <param name="RemainingAmount">The credit left.</param>
/// <param name="Origin">The origin.</param>
public sealed record F24TaxCreditDto(
    Guid Id,
    string TaxCode,
    string ReferenceYear,
    decimal AvailableAmount,
    decimal UsedAmount,
    decimal RemainingAmount,
    string? Origin);
