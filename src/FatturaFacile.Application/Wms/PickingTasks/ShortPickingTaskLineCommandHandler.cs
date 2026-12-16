// <copyright file="ShortPickingTaskLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>Handles <see cref="ShortPickingTaskLineCommand"/>.</summary>
/// <param name="execution">The pick run.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ShortPickingTaskLineCommandHandler(PickExecutionService execution, PickingTaskReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<ShortPickingTaskLineCommand, PickingShortResultDto>
{
    /// <inheritdoc />
    public Task<PickingShortResultDto> Handle(ShortPickingTaskLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingShortResultDto> HandleCoreAsync(ShortPickingTaskLineCommand command, CancellationToken cancellationToken)
    {
        var line = await execution.LineAsync(command.LineId, cancellationToken).ConfigureAwait(false);
        var reconciliation = await execution.ShortAsync(line, command.Quantity.Value!.Value, command.Reason.Value!, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PickingShortResultDto(await reader.LineAsync(line, cancellationToken).ConfigureAwait(false), reconciliation);
    }
}
