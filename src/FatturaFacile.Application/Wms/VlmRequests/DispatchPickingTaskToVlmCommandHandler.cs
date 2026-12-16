// <copyright file="DispatchPickingTaskToVlmCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.Vlm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// Handles <see cref="DispatchPickingTaskToVlmCommand"/>.
/// </summary>
/// <param name="tasks">The pick tasks.</param>
/// <param name="dispatcher">The dispatcher.</param>
/// <param name="reader">The presenter.</param>
public sealed class DispatchPickingTaskToVlmCommandHandler(IRepository<PickingTask> tasks, VlmPickDispatcher dispatcher, VlmRequestReader reader)
    : IRequestHandler<DispatchPickingTaskToVlmCommand, IReadOnlyList<VlmRequestDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<VlmRequestDto>> Handle(DispatchPickingTaskToVlmCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<VlmRequestDto>> HandleCoreAsync(DispatchPickingTaskToVlmCommand command, CancellationToken cancellationToken)
    {
        var task = await tasks.GetByIdAsync(command.TaskId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PickingTaskNotFound();
        var made = await dispatcher.DispatchTaskAsync(task, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(made, cancellationToken).ConfigureAwait(false);
    }
}
