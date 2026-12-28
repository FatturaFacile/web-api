// <copyright file="RetailRateDiscountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The part of a discount on one VAT rate.</summary>
/// <param name="TaxRate">The rate.</param>
/// <param name="DiscountNet">The discount without VAT.</param>
public sealed record RetailRateDiscountDto(decimal TaxRate, decimal DiscountNet);
