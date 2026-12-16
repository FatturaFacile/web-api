// <copyright file="UpdateLocationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Locations;

/// <summary>Handles <see cref="UpdateLocationCommand"/> (Laravel "AssetCatalogController::updateLocation").</summary>
/// <param name="locations">The locations.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateLocationCommandHandler(IRepository<AssetLocation> locations, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateLocationCommand, AssetLocationDto>
{
    /// <inheritdoc/>
    public Task<AssetLocationDto> Handle(UpdateLocationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssetLocationDto> HandleCoreAsync(UpdateLocationCommand request, CancellationToken cancellationToken)
    {
        var location = await locations.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.LocationNotFound();
        if (request.ParentId.Value == location.Id)
        {
            throw AssetManagementErrors.LocationOwnParent();
        }

        LocationRules.Apply(location, request);
        locations.Update(location);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AssetLocationDto>(location);
    }
}
