// <copyright file="StartTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// The operator starts an open task, or one assigned to the operator ("POST /api/v1/wms/tasks/{id}/start").
/// </summary>
/// <param name="TaskId">The task.</param>
public sealed record StartTaskCommand(Guid TaskId) : ICommand<TaskDto>, ITransactionalRequest;
