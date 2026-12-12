// <copyright file="GetCartonTypeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CartonTypes;

/// <summary>
/// Handles <see cref="GetCartonTypeQuery"/>.
/// </summary>
/// <param name="cartons">The carton types.</param>
public sealed class GetCartonTypeQueryHandler(IRepository<CartonType> cartons)
    : IRequestHandler<GetCartonTypeQuery, CartonTypeDto>
{
    /// <inheritdoc/>
    public Task<CartonTypeDto> Handle(GetCartonTypeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CartonTypeDto> HandleCoreAsync(GetCartonTypeQuery request, CancellationToken cancellationToken)
    {
        var carton = await cartons.GetByIdAsync(request.CartonTypeId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.CartonTypeNotFound();
        return CartonTypePresenter.Present(carton);
    }
}
