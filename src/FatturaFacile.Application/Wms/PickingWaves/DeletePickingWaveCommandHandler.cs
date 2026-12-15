// <copyright file="DeletePickingWaveCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Handles <see cref="DeletePickingWaveCommand"/>.</summary>
/// <param name="guard">The guard.</param>
/// <param name="lifecycle">The life cycle.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePickingWaveCommandHandler(PickingWaveGuard guard, PickingWaveLifecycle lifecycle, IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePickingWaveCommand, Unit>
{
    /// <inheritdoc />
    public Task<Unit> Handle(DeletePickingWaveCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePickingWaveCommand command, CancellationToken cancellationToken)
    {
        var wave = await guard.LoadAsync(command.WaveId, cancellationToken).ConfigureAwait(false);
        await lifecycle.DeleteAsync(wave, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
