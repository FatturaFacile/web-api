// <copyright file="StartPickingTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>
/// Takes a pick task for the caller and starts it ("POST /api/v1/wms/picking/tasks/{id}/start").
/// </summary>
/// <param name="Id">The task.</param>
public sealed record StartPickingTaskCommand(Guid Id) : ICommand<PickingTaskDto>, ITransactionalRequest;
