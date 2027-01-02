// <copyright file="ReceivingOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// The order of a notice being received.
/// </summary>
/// <param name="Id">The order.</param>
/// <param name="OrderNumber">The number.</param>
/// <param name="Status">The status.</param>
public sealed record ReceivingOrderDto(
    Guid Id,
    string OrderNumber,
    string Status);
