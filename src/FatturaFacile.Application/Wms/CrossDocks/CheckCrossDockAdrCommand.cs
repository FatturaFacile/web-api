// <copyright file="CheckCrossDockAdrCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Re-runs the ADR check of an order ("POST /api/v1/wms/cross-dock-orders/{id}/adr-check"); it never refuses.
/// </summary>
/// <param name="OrderId">The order.</param>
public sealed record CheckCrossDockAdrCommand(Guid OrderId) : ICommand<CrossDockOrderDto>, ITransactionalRequest;
