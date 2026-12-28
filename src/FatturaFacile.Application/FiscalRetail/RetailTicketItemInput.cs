// <copyright file="RetailTicketItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A line of a ticket to price: price and VAT default to the product.</summary>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The text, required without a product.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The net unit price.</param>
/// <param name="TaxRate">The VAT rate.</param>
public sealed record RetailTicketItemInput(Guid? ProductId, string? Description, decimal? Quantity, decimal? UnitPrice, decimal? TaxRate);
