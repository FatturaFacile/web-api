// <copyright file="PortalInvoiceItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Line item of a customer portal invoice.
/// </summary>
/// <param name="Id">The line identifier.</param>
/// <param name="Description">The line description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="TaxRate">The tax rate percentage.</param>
/// <param name="LineTotal">The line total.</param>
public sealed record PortalInvoiceItemDto(
    Guid Id,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxRate,
    decimal LineTotal);
