// <copyright file="DeleteCrossDockOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Deletes a planned or cancelled cross-dock order ("DELETE /api/v1/wms/cross-dock-orders/{id}").
/// </summary>
/// <param name="OrderId">The order.</param>
public sealed record DeleteCrossDockOrderCommand(Guid OrderId) : ICommand<Unit>, ITransactionalRequest;
