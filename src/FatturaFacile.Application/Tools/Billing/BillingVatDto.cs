// <copyright file="BillingVatDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>The VAT of one rate.</summary>
/// <param name="Rate">The rate in percent.</param>
/// <param name="Taxable">The sum of the lines of the rate.</param>
/// <param name="Tax">The tax on that sum.</param>
public sealed record BillingVatDto(decimal Rate, decimal Taxable, decimal Tax);
