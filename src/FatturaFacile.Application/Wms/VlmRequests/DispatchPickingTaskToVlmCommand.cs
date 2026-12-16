// <copyright file="DispatchPickingTaskToVlmCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// Sends the open stops of a pick task that sit in a zone served by a lift to that lift, one tray request per stop
/// ("POST /api/v1/wms/vlm/picking-tasks/{taskId}/dispatch"). Stops that already have an open or completed request are skipped.
/// </summary>
/// <param name="TaskId">The pick task.</param>
public sealed record DispatchPickingTaskToVlmCommand(Guid TaskId) : ICommand<IReadOnlyList<VlmRequestDto>>;
