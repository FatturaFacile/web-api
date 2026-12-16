// <copyright file="GetPickingTaskQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>
/// Reads a pick task with its stops ("GET /api/v1/wms/picking/tasks/{id}").
/// </summary>
/// <param name="Id">The task.</param>
public sealed record GetPickingTaskQuery(Guid Id) : IQuery<PickingTaskDto>;
