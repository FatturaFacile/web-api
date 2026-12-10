// <copyright file="CpqDownPaymentLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Conversion;

/// <summary>
/// A line of a down payment invoice: the percentage of the net total at one VAT rate.
/// </summary>
/// <param name="Description">The description.</param>
/// <param name="Amount">The net amount.</param>
/// <param name="TaxRate">The VAT rate in percent.</param>
public sealed record CpqDownPaymentLine(string Description, decimal Amount, decimal TaxRate);
