// <copyright file="ItalianVatReceiptLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Receipts;

/// <summary>
/// The takings of a day at one rate.
/// </summary>
/// <param name="Rate">The VAT rate.</param>
/// <param name="Gross">The takings, VAT included.</param>
/// <param name="Nature">The nature at rate zero.</param>
public sealed record ItalianVatReceiptLine(decimal? Rate, decimal? Gross, string? Nature = null);
