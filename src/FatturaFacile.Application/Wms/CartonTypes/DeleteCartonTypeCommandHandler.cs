// <copyright file="DeleteCartonTypeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CartonTypes;

/// <summary>
/// Handles <see cref="DeleteCartonTypeCommand"/> (Laravel "CartonTypeController::destroy").
/// </summary>
/// <param name="cartons">The carton types.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCartonTypeCommandHandler(IRepository<CartonType> cartons, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCartonTypeCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCartonTypeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCartonTypeCommand command, CancellationToken cancellationToken)
    {
        var carton = await cartons.GetByIdAsync(command.CartonTypeId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.CartonTypeNotFound();
        cartons.Remove(carton);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
