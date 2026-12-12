// <copyright file="CancelTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Cancels a task that is not closed yet ("POST /api/v1/wms/tasks/{id}/cancel").
/// </summary>
/// <param name="TaskId">The task.</param>
public sealed record CancelTaskCommand(Guid TaskId) : ICommand<TaskDto>, ITransactionalRequest;
