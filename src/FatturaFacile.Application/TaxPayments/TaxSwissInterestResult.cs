// <copyright file="TaxSwissInterestResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>The interest of the installments.</summary>
/// <param name="Remunerative">The remunerative interest.</param>
/// <param name="Default">The default interest.</param>
/// <param name="Lines">The details.</param>
public sealed record TaxSwissInterestResult(decimal Remunerative, decimal Default, IReadOnlyList<TaxSwissInterestLineDto> Lines);
