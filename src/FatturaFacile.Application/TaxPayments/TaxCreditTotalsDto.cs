// <copyright file="TaxCreditTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>The totals of the drawer.</summary>
/// <param name="Original">The accrued amount.</param>
/// <param name="Used">The reserved amount.</param>
/// <param name="Residual">The available amount.</param>
public sealed record TaxCreditTotalsDto(decimal Original, decimal Used, decimal Residual);
