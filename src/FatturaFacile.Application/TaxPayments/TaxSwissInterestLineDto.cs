// <copyright file="TaxSwissInterestLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Interest of one installment.</summary>
/// <param name="DueDate">The due date.</param>
/// <param name="Kind">"remunerative" or "default".</param>
/// <param name="Days">The days of interest.</param>
/// <param name="Amount">The interest.</param>
public sealed record TaxSwissInterestLineDto(DateOnly DueDate, string Kind, int Days, decimal Amount);
