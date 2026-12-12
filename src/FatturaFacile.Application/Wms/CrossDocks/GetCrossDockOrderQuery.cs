// <copyright file="GetCrossDockOrderQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Shows a cross-dock order ("GET /api/v1/wms/cross-dock-orders/{id}").
/// </summary>
/// <param name="OrderId">The order.</param>
public sealed record GetCrossDockOrderQuery(Guid OrderId) : IQuery<CrossDockOrderDto>;
