// <copyright file="PackingOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The order a packing session packs.
/// </summary>
/// <param name="Id">The order.</param>
/// <param name="OrderNumber">The number.</param>
/// <param name="Customer">The customer.</param>
/// <param name="AddressLines">The shipping address.</param>
/// <param name="ShippingMethod">The shipping method.</param>
public sealed record PackingOrderDto(Guid Id, string OrderNumber, string Customer, IReadOnlyList<string> AddressLines, string? ShippingMethod);
