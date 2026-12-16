// <copyright file="ConfirmPickingTaskLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>Handles <see cref="ConfirmPickingTaskLineCommand"/>.</summary>
/// <param name="execution">The pick run.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfirmPickingTaskLineCommandHandler(PickExecutionService execution, PickingTaskReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<ConfirmPickingTaskLineCommand, PickingTaskLineDto>
{
    /// <inheritdoc />
    public Task<PickingTaskLineDto> Handle(ConfirmPickingTaskLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingTaskLineDto> HandleCoreAsync(ConfirmPickingTaskLineCommand command, CancellationToken cancellationToken)
    {
        var line = await execution.LineAsync(command.LineId, cancellationToken).ConfigureAwait(false);
        await execution.ConfirmAsync(line, command.Quantity.Value, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.LineAsync(line, cancellationToken).ConfigureAwait(false);
    }
}
