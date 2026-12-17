// <copyright file="DeleteSpcCharacteristicCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Handles <see cref="DeleteSpcCharacteristicCommand"/>.</summary>
/// <param name="book">The characteristic book.</param>
/// <param name="characteristics">The characteristics.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteSpcCharacteristicCommandHandler(SpcCharacteristicBook book, IRepository<QualitySpcCharacteristic> characteristics, IUnitOfWork unitOfWork) : IRequestHandler<DeleteSpcCharacteristicCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteSpcCharacteristicCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteSpcCharacteristicCommand request, CancellationToken cancellationToken)
    {
        characteristics.Remove(await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false));

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
