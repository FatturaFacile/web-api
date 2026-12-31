// <copyright file="RetailTicketItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A priced line; a discount line has a negative unit price.</summary>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The text.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The net unit price.</param>
/// <param name="TaxRate">The VAT rate.</param>
public sealed record RetailTicketItemDto(Guid? ProductId, string Description, decimal Quantity, decimal UnitPrice, decimal TaxRate);
