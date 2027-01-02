// <copyright file="AsnOrderRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// The order a notice refers to.
/// </summary>
/// <param name="Id">The order.</param>
/// <param name="OrderNumber">The order number.</param>
public sealed record AsnOrderRefDto(
    Guid Id,
    string OrderNumber);
