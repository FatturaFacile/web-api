// <copyright file="ListShippingCarriersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// Lists the carriers of the tenant and the carriers shared by every tenant, by code.
/// </summary>
public sealed record ListShippingCarriersQuery : IQuery<IReadOnlyList<ShippingCarrierDto>>;
