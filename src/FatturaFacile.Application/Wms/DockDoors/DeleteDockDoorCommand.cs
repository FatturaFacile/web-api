// <copyright file="DeleteDockDoorCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// Removes a dock door ("DELETE /api/v1/wms/dock-doors/{id}"): a soft delete.
/// </summary>
/// <param name="DockDoorId">The door.</param>
public sealed record DeleteDockDoorCommand(Guid DockDoorId) : ICommand<Unit>, ITransactionalRequest;
