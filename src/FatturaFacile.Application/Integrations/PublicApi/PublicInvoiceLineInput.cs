// <copyright file="PublicInvoiceLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>A line of a new draft.</summary>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="TaxRate">The VAT rate.</param>
/// <param name="DiscountPercentage">The discount.</param>
public sealed record PublicInvoiceLineInput(string? Description, decimal? Quantity, decimal? UnitPrice, decimal? TaxRate, decimal? DiscountPercentage);
