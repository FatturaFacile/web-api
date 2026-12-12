// <copyright file="GetDockDoorQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// Reads a dock door ("GET /api/v1/wms/dock-doors/{id}").
/// </summary>
/// <param name="DockDoorId">The door.</param>
public sealed record GetDockDoorQuery(Guid DockDoorId) : IQuery<DockDoorDto>;
