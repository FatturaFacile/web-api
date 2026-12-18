// <copyright file="ExpensePrice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>The money of a line after the server priced it.</summary>
/// <param name="Amount">The gross amount.</param>
/// <param name="Currency">The currency of the line.</param>
/// <param name="ExchangeRate">The rate to the currency of the report.</param>
/// <param name="VatRate">The VAT rate in percent.</param>
/// <param name="VatAmount">The VAT included in the amount.</param>
/// <param name="MileageKm">The kilometres of a mileage line.</param>
/// <param name="MileageRate">The rate per kilometre of a mileage line.</param>
public sealed record ExpensePrice(decimal Amount, string Currency, decimal ExchangeRate, decimal VatRate, decimal VatAmount, decimal? MileageKm, decimal? MileageRate);
