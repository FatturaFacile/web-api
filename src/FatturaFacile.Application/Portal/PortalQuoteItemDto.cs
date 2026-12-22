// <copyright file="PortalQuoteItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Customer portal quote line representation (Laravel "PortalQuoteResource").
/// </summary>
/// <param name="Id">The line identifier.</param>
/// <param name="Description">The line description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="TaxRate">The VAT rate percentage.</param>
/// <param name="DiscountPercentage">The discount percentage.</param>
/// <param name="LineTotal">The line net total.</param>
public sealed record PortalQuoteItemDto(
    Guid Id,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxRate,
    decimal DiscountPercentage,
    decimal LineTotal);
