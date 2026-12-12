// <copyright file="RmaSourceLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Eligibility;

/// <summary>
/// A line of the original sale a return refers to, with the price the customer paid per unit net of VAT and of the line discount.
/// </summary>
/// <param name="Id">The line of the invoice or of the sales order.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity sold.</param>
/// <param name="UnitPrice">The price per unit net of VAT and discount.</param>
/// <param name="TaxRate">The VAT rate.</param>
public sealed record RmaSourceLine(Guid Id, Guid ProductId, string Description, decimal Quantity, decimal UnitPrice, decimal TaxRate);
