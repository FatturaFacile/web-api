// <copyright file="SkipPickingTaskLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>
/// Puts a stop aside ("POST /api/v1/wms/picking/task-lines/{id}/skip"); it stays open until it is picked or closed short.
/// </summary>
/// <param name="LineId">The stop.</param>
public sealed record SkipPickingTaskLineCommand(Guid LineId) : ICommand<PickingTaskLineDto>, ITransactionalRequest;
