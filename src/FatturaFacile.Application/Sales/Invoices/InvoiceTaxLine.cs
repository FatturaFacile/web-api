// <copyright file="InvoiceTaxLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// What the fiscal engine needs of a line: its VAT rate and its net amount after the discount.
/// </summary>
/// <param name="TaxRate">The VAT rate, as a percentage.</param>
/// <param name="Net">The net amount of the line.</param>
public sealed record InvoiceTaxLine(decimal TaxRate, decimal Net);
