// <copyright file="GetTaskQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Shows a task ("GET /api/v1/wms/tasks/{id}").
/// </summary>
/// <param name="TaskId">The task.</param>
public sealed record GetTaskQuery(Guid TaskId) : IQuery<TaskDto>;
