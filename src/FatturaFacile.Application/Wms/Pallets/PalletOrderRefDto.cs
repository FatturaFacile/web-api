// <copyright file="PalletOrderRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// A sales order of a plan group.
/// </summary>
/// <param name="Id">The order.</param>
/// <param name="OrderNumber">The number.</param>
public sealed record PalletOrderRefDto(Guid Id, string OrderNumber);
