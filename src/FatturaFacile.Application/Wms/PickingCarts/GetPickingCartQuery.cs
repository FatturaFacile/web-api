// <copyright file="GetPickingCartQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// Reads a picking cart ("GET /api/v1/wms/picking/carts/{id}").
/// </summary>
/// <param name="PickingCartId">The cart.</param>
public sealed record GetPickingCartQuery(Guid PickingCartId) : IQuery<PickingCartDto>;
