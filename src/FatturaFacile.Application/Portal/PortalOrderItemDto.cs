// <copyright file="PortalOrderItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Customer portal sales order line representation (Laravel "PortalOrderResource").
/// </summary>
/// <param name="Id">The line identifier.</param>
/// <param name="Description">The line description.</param>
/// <param name="Quantity">The ordered quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
public sealed record PortalOrderItemDto(
    Guid Id,
    string Description,
    decimal Quantity,
    decimal UnitPrice);
