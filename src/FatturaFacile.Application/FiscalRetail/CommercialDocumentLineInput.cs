// <copyright file="CommercialDocumentLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A line of a document to issue.</summary>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price without VAT.</param>
/// <param name="TaxRate">The VAT rate.</param>
/// <param name="VatNature">The VAT nature.</param>
public sealed record CommercialDocumentLineInput(string? Description, decimal? Quantity, decimal? UnitPrice, decimal? TaxRate, string? VatNature);
